using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Order.Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Order.Infrastructure.Data.Interceptors
{
    internal class AuditableEntityInterceptor : SaveChangesInterceptor
    {

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            UpdateEntities(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            UpdateEntities(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void UpdateEntities(DbContext? context)
        {
            if (context is not null)
            {
                foreach (var entry in context.ChangeTracker.Entries<IEntity>())
                {
                    if (entry.State == EntityState.Added)
                    {
                        entry.Entity.CreatedBy = "Rijoy";
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                    }
                    if (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.HasChangedOwnEntity())
                    {
                        entry.Entity.ModifiedBy = "Rijoy";
                        entry.Entity.LastModified = DateTime.UtcNow;
                    }
                }
            }
        }
    }

}
public static class Extensions
{
    public static bool HasChangedOwnEntity(this EntityEntry entityEntry) =>
        entityEntry.References.Any(r => r.TargetEntry != null && r.TargetEntry.Metadata.IsOwned() && (r.TargetEntry.State == EntityState.Added || r.TargetEntry.State == EntityState.Modified));
}
