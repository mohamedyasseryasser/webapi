using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using webapi.DTO;
using webapi.models;

namespace webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        public AccountController(UserManager<applicationuser> usermanager,RoleManager<IdentityRole> roleManager,IConfiguration configuration)
        {
            Usermanager = usermanager;
            RoleManager = roleManager;
           
            Configuration = configuration;
        }

        public UserManager<applicationuser> Usermanager { get; }
        public RoleManager<IdentityRole> RoleManager { get; }
        
        public IConfiguration Configuration { get; }
    //    [Authorize(Roles ="admin")]
        [HttpPost("addrole")]
        public async Task<IActionResult> addrole(roledto role)
        {
            if (string.IsNullOrEmpty(role.role))
                return BadRequest("Role name is required");

            
            var roleExist = await RoleManager.RoleExistsAsync(role.role);
            if (roleExist)
                return BadRequest("Role already exists");

            var result = await RoleManager.CreateAsync(new IdentityRole(role.role));

            if (result.Succeeded)
                return Ok($"Role {role.role} created successfully");

            return BadRequest(result.Errors);
        }

        [HttpPost]
        public async Task<IActionResult> register(userdto registerdto)
        {
            if (ModelState.IsValid==true)
            {
                var currentemail = await Usermanager.FindByEmailAsync(registerdto.email);
                if (currentemail!=null)
                {
                    return BadRequest("this email is found");
                }
                applicationuser appuser = new applicationuser();
                appuser.UserName = registerdto.username;
                appuser.Email = registerdto.email;
                 
        
                var result = await Usermanager.CreateAsync(appuser,registerdto.password);
                if (result.Succeeded)
                {
                    await Usermanager.AddToRoleAsync(appuser, "user"); 
                    return await createtoken(appuser);
                }
                return BadRequest(result.Errors.FirstOrDefault());

            }
            return BadRequest(ModelState);
        }
        [Authorize(Roles ="admin")]
        [HttpPost("registerforadmin")]
        public async Task<IActionResult> registerwithrole(userdtowithadmin registerdto)
        {
            if (ModelState.IsValid == true)
            {
                applicationuser appuser = new applicationuser();
                appuser.UserName = registerdto.username;
                appuser.Email = registerdto.email;


                var result = await Usermanager.CreateAsync(appuser, registerdto.password);
                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(registerdto.role))
                    {
                        await Usermanager.AddToRoleAsync(appuser, registerdto.role);
                    }
                    return await createtoken(appuser);

                }
                return BadRequest(result.Errors.FirstOrDefault());

            }
            return BadRequest(ModelState);
        }
        [HttpPost("login")]
        public async Task<IActionResult> login(logindto datafromrequest)
        {
            if (ModelState.IsValid==true)
            {
                
                var currentuser = await Usermanager.FindByNameAsync(datafromrequest.username);
                if (currentuser!=null)
                {
                  
                    var found = await Usermanager.CheckPasswordAsync(currentuser,datafromrequest.password);
                    if (found==true)
                    {
                      return await  createtoken(currentuser);
                    }
                    return BadRequest(ModelState);
                }
                return BadRequest(ModelState);
            }
            return BadRequest(ModelState);
        }
        private async Task<IActionResult> createtoken(applicationuser currentuser)
        {
            SecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["JWT:secret"]));
            //create token
            SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.Name, currentuser.UserName));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, currentuser.Id));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            var roles = await Usermanager.GetRolesAsync(currentuser);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }
            JwtSecurityToken tokenreprestion = new JwtSecurityToken(
                issuer: Configuration["JWT:validissuer"],
                audience: Configuration["JWT:validaudience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: signingCredentials
            );
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(tokenreprestion),
                expire = tokenreprestion.ValidTo
            });
        }
    }

}
