using AirLine.Domain.Entities;
using AirLine.Application.DTOs;
using AirLine.Application.Interfaces.Repositories;
using AirLine.Application.Interfaces;
using AirLine.Application.Exceptions;
using AirLine.Application.Interfaces.Services;

namespace AirLine.Application.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IUserContext _userContext;

        public PermissionService(
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IUserContext userContext)
        {
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _userContext = userContext;
        }

        // CREATE PERMISSION
        public async Task CreatePermissionAsync(CreatePermissionDto dto)
        {
            //  Query side
            var existingPermission = await _unitOfWork
                .PermissionQueries
                .GetByNameAsync(dto.Name.Trim());

            if (existingPermission != null)
                throw new PermissionAlreadyExistsException(dto.Name);

            var permission = new Permission
            {
                Id = Guid.NewGuid(),
                Name = dto.Name.Trim(),
                Description = dto.Description
            };

            //  Command side
            await _unitOfWork.PermissionCommands.AddAsync(permission);

            //  Audit log (this already commits inside AuditService)
            await _auditService.LogAsync(new CreateAuditLogDto
            {
                UserId = _userContext.UserId,
                UserEmail = _userContext.Email,
                Action = "Permission Created",
                EntityName = "Permission",
                EntityId = permission.Id,
                Severity = "Info",
                Description = $"{_userContext.Email} created Permission '{permission.Name}'",
                IPAddress = _userContext.IPAddress
            });

            // Final commit
            await _unitOfWork.CommitAsync();
        }
    }
}