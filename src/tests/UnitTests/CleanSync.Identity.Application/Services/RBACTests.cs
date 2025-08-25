using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CleanSync.Identity.Application.DTOs.Request;
using CleanSync.Identity.Application.DTOs.Response;
using CleanSync.Identity.Application.Interfaces.Services;
using CleanSync.Identity.Application.Services;
using CleanSync.Identity.Domain.Entities;
using CleanSync.Identity.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace CleanSync.Identity.Application.Tests.Services
{
    /// <summary>
    /// Test suite for Role-Based Access Control (RBAC) functionality
    /// </summary>
    public class RBACTests
    {
        private readonly Mock<IRoleService> _mockRoleService;
        private readonly Mock<IPermissionService> _mockPermissionService;
        private readonly Mock<IUserService> _mockUserService;
        private readonly Mock<ICacheService> _mockCacheService;
        private readonly Mock<IAuditService> _mockAuditService;
        private readonly Mock<ILogger<RBACService>> _mockLogger;
        private readonly RBACService _rbacService;

        public RBACTests()
        {
            _mockRoleService = new Mock<IRoleService>();
            _mockPermissionService = new Mock<IPermissionService>();
            _mockUserService = new Mock<IUserService>();
            _mockCacheService = new Mock<ICacheService>();
            _mockAuditService = new Mock<IAuditService>();
            _mockLogger = new Mock<ILogger<RBACService>>();

            _rbacService = new RBACService(
                _mockRoleService.Object,
                _mockPermissionService.Object,
                _mockUserService.Object,
                _mockCacheService.Object,
                _mockAuditService.Object,
                _mockLogger.Object
            );
        }

        #region Permission Check Tests

        [Fact]
        public async Task CheckPermission_WithDirectRolePermission_ShouldGrantAccess()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var resource = "WorkerManagement";
            var action = "View";

            var userRoles = new List<Role>
            {
                new Role { RoleId = Guid.NewGuid(), RoleName = "Supervisor", HierarchyLevel = 2 }
            };

            var permissions = new List<Permission>
            {
                new Permission
                {
                    PermissionId = Guid.NewGuid(),
                    Resource = resource,
                    Action = action,
                    IsActive = true
                }
            };

            _mockRoleService.Setup(x => x.GetUserRolesAsync(userId))
                .ReturnsAsync(userRoles);

            _mockPermissionService.Setup(x => x.GetPermissionsForRolesAsync(
                It.IsAny<List<Guid>>()))
                .ReturnsAsync(permissions);

            // Act
            var result = await _rbacService.CheckPermissionAsync(userId, resource, action);

            // Assert
            result.Should().BeTrue();

            // Verify audit log
            _mockAuditService.Verify(x => x.LogAccessCheckAsync(
                userId,
                resource,
                action,
                true,
                "Direct role permission"), Times.Once);
        }

        [Fact]
        public async Task CheckPermission_WithHierarchicalInheritance_ShouldGrantAccess()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var resource = "Reports";
            var action = "View";

            var userRoles = new List<Role>
            {
                new Role
                {
                    RoleId = Guid.NewGuid(),
                    RoleName = "Admin",
                    HierarchyLevel = 1,
                    InheritsFrom = null
                }
            };

            // Admin doesn't have direct permission, but Manager does
            var managerRole = new Role
            {
                RoleId = Guid.NewGuid(),
                RoleName = "Manager",
                HierarchyLevel = 2
            };

            var permissions = new List<Permission>
            {
                new Permission
                {
                    PermissionId = Guid.NewGuid(),
                    Resource = resource,
                    Action = action,
                    RoleId = managerRole.RoleId
                }
            };

            _mockRoleService.Setup(x => x.GetUserRolesAsync(userId))
                .ReturnsAsync(userRoles);

            _mockRoleService.Setup(x => x.GetInheritedRolesAsync(userRoles[0].RoleId))
                .ReturnsAsync(new List<Role> { managerRole });

            _mockPermissionService.Setup(x => x.GetPermissionsForRolesAsync(
                It.IsAny<List<Guid>>()))
                .ReturnsAsync(permissions);

            // Act
            var result = await _rbacService.CheckPermissionAsync(userId, resource, action);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task CheckPermission_WithDynamicRole_ShouldEvaluateConditions()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var resource = "PremiumFeatures";
            var action = "Access";

            var userRoles = new List<Role>
            {
                new Role { RoleId = Guid.NewGuid(), RoleName = "Worker", HierarchyLevel = 4 }
            };

            var dynamicRole = new Role
            {
                RoleId = Guid.NewGuid(),
                RoleName = "PremiumWorker",
                IsDynamic = true,
                Condition = "Performance > 4.5"
            };

            _mockRoleService.Setup(x => x.GetUserRolesAsync(userId))
                .ReturnsAsync(userRoles);

            _mockRoleService.Setup(x => x.GetDynamicRolesForUserAsync(userId))
                .ReturnsAsync(new List<Role> { dynamicRole });

            _mockRoleService.Setup(x => x.EvaluateDynamicRoleConditionAsync(
                userId,
                dynamicRole.Condition))
                .ReturnsAsync(true);

            var permissions = new List<Permission>
            {
                new Permission
                {
                    Resource = resource,
                    Action = action,
                    RoleId = dynamicRole.RoleId
                }
            };

            _mockPermissionService.Setup(x => x.GetPermissionsForRolesAsync(
                It.IsAny<List<Guid>>()))
                .ReturnsAsync(permissions);

            // Act
            var result = await _rbacService.CheckPermissionAsync(userId, resource, action);

            // Assert
            result.Should().BeTrue();

            _mockAuditService.Verify(x => x.LogAccessCheckAsync(
                userId,
                resource,
                action,
                true,
                "Dynamic role: PremiumWorker"), Times.Once);
        }

        [Fact]
        public async Task CheckPermission_WithTimeBasedPolicy_ShouldEnforceTimeRestrictions()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var resource = "SensitiveData";
            var action = "Export";

            var userRoles = new List<Role>
            {
                new Role { RoleId = Guid.NewGuid(), RoleName = "DataAnalyst" }
            };

            var permission = new Permission
            {
                PermissionId = Guid.NewGuid(),
                Resource = resource,
                Action = action,
                RoleId = userRoles[0].RoleId,
                PolicyName = "WorkingHoursOnly"
            };

            _mockRoleService.Setup(x => x.GetUserRolesAsync(userId))
                .ReturnsAsync(userRoles);

            _mockPermissionService.Setup(x => x.GetPermissionsForRolesAsync(
                It.IsAny<List<Guid>>()))
                .ReturnsAsync(new List<Permission> { permission });

            // Simulate outside working hours
            _mockPermissionService.Setup(x => x.EvaluatePolicyAsync(
                "WorkingHoursOnly",
                It.IsAny<PolicyContext>()))
                .ReturnsAsync(false);

            // Act
            var result = await _rbacService.CheckPermissionAsync(userId, resource, action);

            // Assert
            result.Should().BeFalse();

            _mockAuditService.Verify(x => x.LogAccessCheckAsync(
                userId,
                resource,
                action,
                false,
                "Policy failed: WorkingHoursOnly"), Times.Once);
        }

        [Fact]
        public async Task CheckPermission_WithCachedResult_ShouldReturnFromCache()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var resource = "Dashboard";
            var action = "View";
            var cacheKey = $"permission:{userId}:{resource}:{action}";

            _mockCacheService.Setup(x => x.GetAsync<bool?>(cacheKey))
                .ReturnsAsync(true);

            // Act
            var result = await _rbacService.CheckPermissionAsync(userId, resource, action);

            // Assert
            result.Should().BeTrue();

            // Verify no role/permission lookup was done
            _mockRoleService.Verify(x => x.GetUserRolesAsync(It.IsAny<Guid>()), Times.Never);
            _mockPermissionService.Verify(x => x.GetPermissionsForRolesAsync(
                It.IsAny<List<Guid>>()), Times.Never);
        }

        #endregion

        #region Role Management Tests

        [Fact]
        public async Task CreateRole_WithValidData_ShouldCreateRole()
        {
            // Arrange
            var createRoleDto = new CreateRoleDto
            {
                RoleName = "TeamLead",
                Description = "Team Lead role with management permissions",
                HierarchyLevel = 3,
                InheritsFromRoleId = Guid.NewGuid()
            };

            var createdRole = new Role
            {
                RoleId = Guid.NewGuid(),
                RoleName = createRoleDto.RoleName,
                Description = createRoleDto.Description,
                HierarchyLevel = createRoleDto.HierarchyLevel,
                InheritsFromId = createRoleDto.InheritsFromRoleId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _mockRoleService.Setup(x => x.RoleExistsAsync(createRoleDto.RoleName))
                .ReturnsAsync(false);

            _mockRoleService.Setup(x => x.CreateRoleAsync(It.IsAny<Role>()))
                .ReturnsAsync(createdRole);

            // Act
            var result = await _rbacService.CreateRoleAsync(createRoleDto);

            // Assert
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.Role.Should().NotBeNull();
            result.Role.RoleName.Should().Be(createRoleDto.RoleName);

            _mockAuditService.Verify(x => x.LogRoleManagementAsync(
                It.IsAny<Guid>(),
                "RoleCreated",
                createdRole.RoleId,
                It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task CreateRole_WithDuplicateName_ShouldReturnError()
        {
            // Arrange
            var createRoleDto = new CreateRoleDto
            {
                RoleName = "ExistingRole",
                Description = "Duplicate role"
            };

            _mockRoleService.Setup(x => x.RoleExistsAsync(createRoleDto.RoleName))
                .ReturnsAsync(true);

            // Act
            var result = await _rbacService.CreateRoleAsync(createRoleDto);

            // Assert
            result.Success.Should().BeFalse();
            result.Error.Should().Be("A role with this name already exists");
        }

        [Fact]
        public async Task AssignRoleToUser_WithValidData_ShouldAssignRole()
        {
            // Arrange
            var assignDto = new AssignRoleDto
            {
                UserId = Guid.NewGuid(),
                RoleId = Guid.NewGuid(),
                EffectiveFrom = DateTime.UtcNow,
                EffectiveTo = DateTime.UtcNow.AddYears(1)
            };

            var user = new User { UserId = assignDto.UserId, Email = "user@example.com" };
            var role = new Role { RoleId = assignDto.RoleId.Value, RoleName = "Manager" };

            _mockUserService.Setup(x => x.GetUserByIdAsync(assignDto.UserId))
                .ReturnsAsync(user);

            _mockRoleService.Setup(x => x.GetRoleByIdAsync(assignDto.RoleId.Value))
                .ReturnsAsync(role);

            _mockRoleService.Setup(x => x.UserHasRoleAsync(assignDto.UserId, assignDto.RoleId.Value))
                .ReturnsAsync(false);

            // Act
            var result = await _rbacService.AssignRoleToUserAsync(assignDto);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Contain("Role assigned successfully");

            _mockRoleService.Verify(x => x.AssignRoleToUserAsync(
                assignDto.UserId,
                assignDto.RoleId.Value,
                It.IsAny<DateTime?>(),
                It.IsAny<DateTime?>()), Times.Once);

            // Verify cache invalidation
            _mockCacheService.Verify(x => x.RemoveByPrefixAsync($"permission:{assignDto.UserId}:"), Times.Once);
        }

        [Fact]
        public async Task RemoveRoleFromUser_ShouldRemoveRoleAndInvalidateCache()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var roleId = Guid.NewGuid();

            _mockRoleService.Setup(x => x.UserHasRoleAsync(userId, roleId))
                .ReturnsAsync(true);

            // Act
            var result = await _rbacService.RemoveRoleFromUserAsync(userId, roleId);

            // Assert
            result.Should().BeTrue();

            _mockRoleService.Verify(x => x.RemoveRoleFromUserAsync(userId, roleId), Times.Once);
            _mockCacheService.Verify(x => x.RemoveByPrefixAsync($"permission:{userId}:"), Times.Once);
        }

        #endregion

        #region Permission Management Tests

        [Fact]
        public async Task GrantPermissionToRole_WithValidData_ShouldGrantPermission()
        {
            // Arrange
            var grantDto = new GrantPermissionDto
            {
                RoleId = Guid.NewGuid(),
                Resource = "Reports",
                Action = "Export",
                PolicyName = "DataExportPolicy"
            };

            var role = new Role { RoleId = grantDto.RoleId, RoleName = "DataAnalyst" };

            _mockRoleService.Setup(x => x.GetRoleByIdAsync(grantDto.RoleId))
                .ReturnsAsync(role);

            _mockPermissionService.Setup(x => x.PermissionExistsForRoleAsync(
                grantDto.RoleId,
                grantDto.Resource,
                grantDto.Action))
                .ReturnsAsync(false);

            var createdPermission = new Permission
            {
                PermissionId = Guid.NewGuid(),
                RoleId = grantDto.RoleId,
                Resource = grantDto.Resource,
                Action = grantDto.Action,
                PolicyName = grantDto.PolicyName
            };

            _mockPermissionService.Setup(x => x.CreatePermissionAsync(It.IsAny<Permission>()))
                .ReturnsAsync(createdPermission);

            // Act
            var result = await _rbacService.GrantPermissionToRoleAsync(grantDto);

            // Assert
            result.Success.Should().BeTrue();
            result.Permission.Should().NotBeNull();

            // Verify cache invalidation for all users with this role
            _mockCacheService.Verify(x => x.RemoveByPrefixAsync($"permission:"), Times.Once);
        }

        [Fact]
        public async Task RevokePermissionFromRole_ShouldRevokeAndInvalidateCache()
        {
            // Arrange
            var roleId = Guid.NewGuid();
            var permissionId = Guid.NewGuid();

            _mockPermissionService.Setup(x => x.GetPermissionByIdAsync(permissionId))
                .ReturnsAsync(new Permission
                {
                    PermissionId = permissionId,
                    RoleId = roleId
                });

            // Act
            var result = await _rbacService.RevokePermissionFromRoleAsync(roleId, permissionId);

            // Assert
            result.Should().BeTrue();

            _mockPermissionService.Verify(x => x.DeletePermissionAsync(permissionId), Times.Once);
            _mockCacheService.Verify(x => x.RemoveByPrefixAsync($"permission:"), Times.Once);
        }

        #endregion

        #region Role Hierarchy Tests

        [Fact]
        public async Task GetEffectivePermissions_ShouldIncludeInheritedPermissions()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var adminRole = new Role
            {
                RoleId = Guid.NewGuid(),
                RoleName = "Admin",
                HierarchyLevel = 1
            };
            var managerRole = new Role
            {
                RoleId = Guid.NewGuid(),
                RoleName = "Manager",
                HierarchyLevel = 2,
                InheritsFromId = adminRole.RoleId
            };

            var adminPermissions = new List<Permission>
            {
                new Permission { Resource = "System", Action = "Manage" },
                new Permission { Resource = "Users", Action = "Delete" }
            };

            var managerPermissions = new List<Permission>
            {
                new Permission { Resource = "Reports", Action = "View" },
                new Permission { Resource = "Team", Action = "Manage" }
            };

            _mockRoleService.Setup(x => x.GetUserRolesAsync(userId))
                .ReturnsAsync(new List<Role> { managerRole });

            _mockRoleService.Setup(x => x.GetInheritedRolesAsync(managerRole.RoleId))
                .ReturnsAsync(new List<Role> { adminRole });

            _mockPermissionService.Setup(x => x.GetPermissionsForRoleAsync(adminRole.RoleId))
                .ReturnsAsync(adminPermissions);

            _mockPermissionService.Setup(x => x.GetPermissionsForRoleAsync(managerRole.RoleId))
                .ReturnsAsync(managerPermissions);

            // Act
            var result = await _rbacService.GetEffectivePermissionsAsync(userId);

            // Assert
            result.Should().NotBeNull();
            result.Permissions.Should().HaveCount(4);
            result.Permissions.Should().Contain(p => p.Resource == "System" && p.Action == "Manage");
            result.Permissions.Should().Contain(p => p.Resource == "Reports" && p.Action == "View");
        }

        #endregion

        #region Policy Evaluation Tests

        [Fact]
        public async Task EvaluatePolicy_WithComplexConditions_ShouldEvaluateCorrectly()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var policyContext = new PolicyContext
            {
                UserId = userId,
                Resource = "SensitiveData",
                Action = "Export",
                IpAddress = "192.168.1.100",
                RequestTime = DateTime.UtcNow,
                AdditionalData = new Dictionary<string, object>
                {
                    { "DataClassification", "Confidential" },
                    { "ExportSize", 1000000 }
                }
            };

            var policy = new Policy
            {
                PolicyName = "DataExportPolicy",
                Rules = new List<PolicyRule>
                {
                    new PolicyRule
                    {
                        Type = "TimeWindow",
                        Parameters = new { StartHour = 9, EndHour = 17 }
                    },
                    new PolicyRule
                    {
                        Type = "IpWhitelist",
                        Parameters = new { AllowedRanges = new[] { "192.168.1.0/24" } }
                    },
                    new PolicyRule
                    {
                        Type = "DataSizeLimit",
                        Parameters = new { MaxSize = 5000000 }
                    }
                }
            };

            _mockPermissionService.Setup(x => x.GetPolicyAsync("DataExportPolicy"))
                .ReturnsAsync(policy);

            _mockPermissionService.Setup(x => x.EvaluatePolicyRuleAsync(
                It.IsAny<PolicyRule>(),
                It.IsAny<PolicyContext>()))
                .ReturnsAsync(true);

            // Act
            var result = await _rbacService.EvaluatePolicyAsync("DataExportPolicy", policyContext);

            // Assert
            result.Should().BeTrue();

            _mockAuditService.Verify(x => x.LogPolicyEvaluationAsync(
                userId,
                "DataExportPolicy",
                true,
                It.IsAny<object>()), Times.Once);
        }

        #endregion
    }
}