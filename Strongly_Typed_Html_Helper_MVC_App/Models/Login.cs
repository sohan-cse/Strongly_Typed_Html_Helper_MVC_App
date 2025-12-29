using System.ComponentModel;

namespace Strongly_Typed_Html_Helper_MVC_App.Models
{
    public class Login
    {
        [DisplayName("User Name")]
        public string UserName { get; set; }
        [DisplayName("Password")]
        public string Password { get; set; }
    }
}
