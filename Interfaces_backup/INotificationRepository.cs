using V6.Models;
using System.Collections.Generic;
using System.Security.Claims;

namespace V6.Interfaces
{
    public interface INotificationRepository
    {
        Task<List<Notification>> GetAllNotificationsAsync();
        Task<Notification> GetNotificationByIdAsync(long id);
        Task AddNotificationAsync(Notification notification);

        Task<bool> MarkAsReadAsync(long id);

        Task UpdateNotificationAsync(Notification notification);
        Task DeleteNotificationAsync(long id);
        Task ClearAllNotificationsAsync();

    }
}
