using KKESH_ROP.Enums;

namespace KKESH_ROP.DTO.Helpers;

public class TokenDto
{
    public string _id { get; set; }
    public string Email { get; set; }
    public UserRoleEnum Role { get; set; }
}