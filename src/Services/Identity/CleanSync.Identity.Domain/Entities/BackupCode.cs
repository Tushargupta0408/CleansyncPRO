
/*
 * File: BackupCode.cs
 * Project: CleanSync.Identity.Domain
 * Layer: Domain Layer (Entity)
 * Author: Sushant Bahadure
 * 
 * Description:
 * ------------
 * The BackupCode entity represents secure one-time-use codes generated for users (Customer or Worker)
 * as a fallback method when Multi-Factor Authentication (MFA) is enabled but their primary MFA method 
 * (e.g., phone, authenticator app) is unavailable or lost.
 * 
 * Purpose:
 * --------
 * - Enables users to recover access to their accounts in case they can't complete the usual MFA challenge.
 * - Ensures continued security by associating each code with a specific user and expiration time.
 * - Each code is hashed for security, marked used after activation, and tracked by metadata like usage time, IP, etc.
 * - Supports generating codes in batches (e.g., 5-10 backup codes at once), each with a shared BatchId.
 * 
 * Key Features:
 * -------------
 * - Tracks usage, expiration, and creation time of each code.
 * - Contains navigation properties to either a Customer or Worker (determined by UserType).
 * - Helps maintain secure, auditable fallback authentication workflows.
 * 
 * Notes:
 * ------
 * - These codes are stored hashed (like passwords) to prevent misuse if compromised.
 * - This entity does not apply to Admins, assuming Admins use stricter MFA recovery flows.
 * - This is part of the overall MFA and account security strategy within the CleanSync Identity module.
 */


using System;
using CleanSync.Identity.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace CleanSync.Identity.Domain.Entities

{

   


    /// <summary>
    /// Represents backup codes for account recovery when MFA device is unavailable
    /// </summary>
    public class BackupCode 
    {

        /// <summary>
        /// Primary key (GUID)
        /// </summary>
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// The user ID this backup code belongs to
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Type of user (Customer, Worker)
        /// </summary>
        public UserType UserType { get; set; }

        /// <summary>
        /// The backup code (hashed)
        /// </summary>
        public string CodeHash { get; set; }

        /// <summary>
        /// Whether this code has been used
        /// </summary>
        public bool IsUsed { get; set; } = false;

        /// <summary>
        /// When this code was used
        /// </summary>
        public DateTime? UsedAt { get; set; }

        /// <summary>
        /// IP address from which the code was used
        /// </summary>
        public string UsedFromIP { get; set; }

        /// <summary>
        /// When this backup code was generated
        /// </summary>
        public DateTime GeneratedAt { get; set; }

        /// <summary>
        /// When this backup code expires
        /// </summary>
        public DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Batch identifier for codes generated together
        /// </summary>
        public string BatchId { get; set; }

        /// <summary>
        /// Sequence number within the batch
        /// </summary>
        public int SequenceNumber { get; set; }

        /// <summary>
        /// Navigation property to the customer
        /// </summary>
        public virtual Customer Customer { get; set; }

        /// <summary>
        /// Navigation property to the worker
        /// </summary>
        public virtual Worker Worker { get; set; }
    }
}