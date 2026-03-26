# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-03-26

### Added
- Initial release of EfCore.AuditTrail
- Automatic audit field stamping (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy)
- Full change history logging to AuditLogs table with old/new values
- User attribution via ICurrentUserProvider abstraction
- HttpContextUserProvider for web applications
- AuditIgnoreAttribute for excluding sensitive properties
- SoftDeleteAttribute for logical deletes
- Queryable audit log helpers via extension methods
- Multi-tenant support via TenantId property convention
- IP address tracking (optional)
- Zero-configuration setup via AddAuditTrail()
- Support for .NET 6, 7, 8, and 9
- Comprehensive unit and integration tests
- Sample ASP.NET Core API demonstrating usage

### Features
- EF Core 8.* interceptor-based implementation
- Automatic timestamp and user resolution
- JSON serialization of entity snapshots
- Database indexes on common query patterns
- Migration helpers for AuditLogs table creation
