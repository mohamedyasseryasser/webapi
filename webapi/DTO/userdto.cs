using System.ComponentModel.DataAnnotations;

namespace webapi.DTO
{
    public class userdto
    {
        [Required]
        public string username { get; set; }
        public string email { get; set; }
       
        public string phonenumber { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("password")]
        public string confirmpassword { get; set; }
    }
    public class userdtowithadmin
    {
        [Required]
        public string username { get; set; }
        public string email { get; set; }
        public string role { get; set; }
        public string phonenumber { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string password { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("password")]
        public string confirmpassword { get; set; }
    }
    public class logindto
    {
        public string username { get; set; }
        public string password { get; set; }
    }
    public class roledto
    {
        public string role { get; set; }
    }
}
