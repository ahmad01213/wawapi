using System;
using wawapi.Models;
using wawapi.ViewModels;

namespace wawapi.Serveries.UserService
{
	public interface IUserService
	{
		Task<object> Register(UserForRegister userForRegister);
		Task<object> IsUserRegistered(string UserName);
		Task<object> LoginAdmin(AdminForLoginRequest adminForLogin);
		Task<object> LoginUser(UserForLogin userForLogin);
		Task<object> RegisterAdmin(UserForRegister adminForRegister);
		Task<UserDetailResponse> UpdateUser(UserForUpdate userForUpdate);
		Task<bool> UpdateDeviceToken(string Token,string UserId);
		Task<UserDetailResponse> GetUser(string UserId);
		Task<bool> DeleteAccount(string UserId);
		
		
		
		// New CRUD operations with pagination and search
		Task<(List<UserDetailResponse> Users, int TotalCount)> GetUsers(UserSearchParams searchParams);
		Task<UserDetailResponse> CreateUser(UserForRegister userForRegister);
		Task<UserDetailResponse> UpdateUserById(string userId, UserForUpdate userForUpdate);
		Task<bool> DeleteUser(string userId);

		// Additional methods for Stores controller
		Task<UserDetailResponse> GetUserById(string id);
		Task<List<UserDetailResponse>> GetUsersByRole(string role);

		// Dashboard statistics
		Task<GrowthStatistics> GetGrowthStatistics();
	}
}
