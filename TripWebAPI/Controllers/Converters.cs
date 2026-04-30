using DTO;
using TripWebAPI.Models;

namespace TripAPI
{
    public class Converters
    {
        public User Convert(UserDTO user)
        {
            return new User()
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                ClassNumber = user.ClassNumber,
                UserType = user.UserType
            };
        }

        public UserDTO Convert(User user)
        {
            return new UserDTO()
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                ClassNumber = user.ClassNumber,
                UserType = user.UserType
            };
        }

        public List<UserDTO> Convert(List<User> users)
        {
            return users.Select(u => Convert(u)).ToList();
        }
    }
}