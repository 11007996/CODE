using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Tokens;
using POMS_API.Helper.Services;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace POMS_API.Models
{
    public class BaseClass
    {
        /// <summary>
        /// 登陆账号密码
        /// </summary>
        public class LoginInput
        {
            public required string UserNo { get; set; }
            public required string Password { get; set; }
            public required string Appversion {  get; set; }
        }
        /// <summary>
        /// 接口的返回信息
        /// </summary>
        public class APIReturn
        {
            public string msg { get; set; }
            public int status { get; set; }
            public List<object> data { get; set; } = new List<object>();

        }

        /// <summary>
        /// 公共方法
        /// </summary>
        public class Common
        {
            //获取菜单权限等级
            public int GetMenuAuthority(int empid, string funPage)
            {
                string sSql = "select nvl(max(AUTHORITY_LEVEL),0) from POMS.sys_role_emp a,POMS.SYS_ROLE b,poms.sys_program c where a.role_id=b.role_id(+) and b.PROGRAM_CODE=c.PROGRAM_CODE and b.enabled='Y' and c.enabled='Y' and a.EMP_ID=:emp and c.FUN_PAGE=:page";
                var paras = new Dictionary<string, Object>();
                paras.Add("emp", empid);
                paras.Add("page", funPage);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                return int.Parse(dt.Rows[0][0].ToString());
            }
            
        }

    }
}
