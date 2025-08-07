using ITAutomationRequestMgt.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Data;
using System.Reflection.Emit;
using ITAutomationRequestMgt.Core.DTOs;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security;
using System.Xml.Serialization;
using ITAutomationRequestMgt.Data.Entities;
//using System.Runtime.Remoting.Contexts;

namespace ITAutomationRequestMgt.Data
{
    public class APPContext : DbContext
    {
        public APPContext(DbContextOptions<APPContext> options)
       : base(options)
        {
        }


        public DbSet<AppUser> AppUsers { get; set; }

        public DbSet<Function> Functions { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<EmailLog> EmailLogs { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<LoginAttemptLog> LoginAttemptLogs { get; set; }

        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<PasswordHistory> PasswordHistories { get; set; }
       
        public DbSet<LoginToken> LoginTokens { get; set; }
        public DbSet<ApplicationRequest> ApplicationRequests { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<ChangeRequest> ChangeRequests { get; set; }
        public DbSet<ApplicationRequestDocument> ApplicationRequestDocuments { get; set; }
        public DbSet<ApplicationRequestComments> ApplicationRequestComments { get; set; }
       






        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            FilterQuery(builder);
            IndexFields(builder);
            //  builder.Seed();
        }
        private void IndexFields(ModelBuilder builder)
        {
            //  builder.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();

            //   builder.Entity<RequestApproval>().HasIndex(x => new { x.RequestID, x.DesignationId }).IsUnique();

        }
        private void FilterQuery(ModelBuilder builder)
        {

        }
    }
}
