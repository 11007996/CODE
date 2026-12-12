using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using POMS_API.Helper;
using POMS_API.Helper.Services;
using POMS_API.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System.Xml.Linq;
using static POMS_API.Models.BaseClass;
using static POMS_API.Models.RequestClass;

namespace POMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BaseController : Controller
    {
        public BaseController()
        {
            IConfiguration configuration = new ConfigurationBuilder().SetBasePath(Environment.CurrentDirectory).AddJsonFile("appsettings.json").Build();
            DBhelper.mesdbhelper.connString = configuration.GetConnectionString("DefaultConnection");
        }

        #region 登陆
        private readonly UserService _userService = new UserService();
        private readonly TokenService _tokenService= new TokenService();

        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="loginInput">登陆实体类</param>
        /// <returns></returns>
        [HttpPost("Login", Name = "Login")]
        public APIReturn Login(LoginInput loginInput)
        {
            APIReturn apiReturn = new APIReturn();
            var user = _userService.Authenticate(loginInput.UserNo, loginInput.Password);
            if (user.UserId == 0)
            {
                apiReturn.status = 101;
                apiReturn.msg = "用户名错误";
                return apiReturn;
            }
            if(user.PasswordHash=="0")
            {
                apiReturn.status = 101;
                apiReturn.msg = "密码错误";
                return apiReturn;
            }

            TokenDate tokens = _tokenService.GeTokens(user.UserId, user.Username,loginInput.Appversion);
            if (tokens == null)
            {
                apiReturn.status = 102;
                apiReturn.msg = "获取JWT失败";
                return apiReturn;
            }
            else
            {
                string res = _userService.CheckPwdExpire(loginInput.UserNo);
                if(res.StartsWith("OK"))
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "登陆成功";
                    apiReturn.data.Add(tokens);
                    apiReturn.data.Add(new Dictionary<string, int> { { "userId", user.UserId } });
                }
                else if(res.StartsWith("1"))
                {
                    apiReturn.status = 0;
                    apiReturn.msg = res;
                    apiReturn.data.Add(tokens);
                    apiReturn.data.Add(new Dictionary<string, int> { { "userId", user.UserId } });
                }
                else if(res.StartsWith("2"))
                {
                    apiReturn.status = 106;
                    apiReturn.msg = res;
                }

                    return apiReturn;
            }
        }
        #endregion

        #region 获取APP程序最新版本号
        /// <summary>
        /// 从后台获取APP程序最新版本号及更新时间  
        /// </summary>
        /// <returns></returns>
        [HttpGet("getAppVersion", Name = "getAppVersion")]
        public APIReturn getAppVersion()
        {
            string sSql = "select PARAM_VALUE,UPDATE_TIME from poms.sys_base_param where PROGRAM='POMS' and PARAM_NAME='app-version' and ENABLED='Y'";
            DataTable dt = DBhelper.mesdbhelper.ExecuteDataTable(sSql);
            if (dt.Rows.Count>0)
            {
                APIReturn apiReturn = new APIReturn();
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(dt.Rows[0][0].ToString());
                apiReturn.data.Add(dt.Rows[0][1].ToString());
                return apiReturn;
            }
            else
            {
                APIReturn apiReturn = new APIReturn();
                apiReturn.status = 201;
                apiReturn.msg = "APP程序版本号未维护，联系IT运维人员";
                return apiReturn;
            }


        }
        #endregion

        #region 验证Token
        /// <summary>
        /// 验证Token
        /// </summary>
        /// <returns></returns>
        [HttpGet("CheckToken", Name = "CheckToken")]
        public APIReturn CheckToken()
        {
            TokenService tokenService = new TokenService();
            string jwt = HttpContext.Request.Headers["Authorization"];
            TokenService.ReturnInfo returninfo = tokenService.CheckToken(jwt);
            APIReturn apiReturn = new APIReturn();
            apiReturn.status = returninfo.status;
            apiReturn.msg = returninfo.msg;
            return apiReturn;
        }

        #endregion

        #region 获取操作菜单
        /// <summary>
        /// 获取操作菜单
        /// </summary>
        /// <param name="userid">员工ID</param>
        /// <returns></returns>
        [HttpGet("GetMenu",Name = "GetMenu")]
        public APIReturn GetMenu(int empid)
        {
            APIReturn apiReturn = new APIReturn();
            List<string[]> menus = new List<string[]>();
            string sSql = "select distinct B.PROGRAM_CODE,C.FUN_CN,C.FUN_PAGE from POMS.sys_role_emp A,POMS.SYS_ROLE B,poms.sys_program C WHERE A.ROLE_ID=B.ROLE_ID(+) AND B.PROGRAM_CODE=C.PROGRAM_CODE(+) AND B.ENABLED='Y' AND C.ENABLED='Y' AND A.EMP_ID=:emp ORDER BY B.PROGRAM_CODE";
            var paras = new Dictionary<string, Object>();
            paras.Add("emp", empid);
            DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
            if(dt.Rows.Count>0)
            {
                for(int i =0;i<dt.Rows.Count;i++)
                {
                    menus.Add(new string[] { dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString(), dt.Rows[i][2].ToString() });
                }
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(menus);
            }
            else
            {
                apiReturn.status = 203;
                apiReturn.msg = "无菜单权限";
            }
            return apiReturn;
        }
        #endregion

        #region 获取菜单权限等级
        /// <summary>
        /// 获取菜单权限等级
        /// </summary>
        /// <param name="userid"></param>
        /// <param name="funPage">页面英文名称</param>
        /// <returns></returns>
        [HttpGet("GetMenuAuthority", Name = "GetMenuAuthority")]
        public APIReturn GetMenuAuthority(int empid, string funPage)
        {
            APIReturn apiReturn = new APIReturn();
            string sSql = "select nvl(max(AUTHORITY_LEVEL),1) from POMS.sys_role_emp a,POMS.SYS_ROLE b,poms.sys_program c where a.role_id=b.role_id(+) and b.PROGRAM_CODE=c.PROGRAM_CODE and b.enabled='Y' and c.enabled='Y' and a.EMP_ID=:emp and c.FUN_PAGE=:page";
            var paras = new Dictionary<string, Object>();
            paras.Add("emp", empid);
            paras.Add("page", funPage);
            DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
            if (dt.Rows.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(dt.Rows[0][0].ToString());
            }
            return apiReturn;
        }
        #endregion


        #region 修改密码
        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="changePwd"></param>
        /// <returns></returns>
        [HttpPut("ChangePassword",Name = "ChangePassword")]
        public APIReturn ChangePassword(ChangePwd changePwd)
        {
            APIReturn apiReturn = new APIReturn();
            var user = _userService.Authenticate(changePwd.empno, changePwd.oldPwd);
            if (user.UserId == 0)
            {
                apiReturn.status = 105;
                apiReturn.msg = "用户名错误";
                return apiReturn;
            }
            if (user.PasswordHash == "0")
            {
                apiReturn.status = 105;
                apiReturn.msg = "密码错误";
                return apiReturn;
            }

            if (changePwd.newPwd_a!=changePwd.newPwd_b)
            {
                apiReturn.status = 105;
                apiReturn.msg = "两次密码不一致";
                return apiReturn;
            }
            if(changePwd.newPwd_a == changePwd.oldPwd)
            {
                apiReturn.status = 105;
                apiReturn.msg = "新密码与旧密码相同";
                return apiReturn;
            }

            string hashpwd = _userService.GetHashPassword(changePwd.newPwd_a);
            BasicData.User userinfo = new BasicData.User();
            string res = userinfo.changePwd(changePwd.empid, changePwd.empno, hashpwd);
            if(res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "修改完成";
                return apiReturn;
            }
            else
            {
                apiReturn.status = 105;
                apiReturn.msg = res;
                return apiReturn;
            }
        }
        #endregion

        #region 获取员工ID
        /// <summary>
        /// 获取员工ID
        /// </summary>
        /// <param name="empno"></param>
        /// <returns></returns>
        [HttpGet("GetEmpId",Name = "GetEmpId")]
        public APIReturn GetEmpId(string empno)
        {
            
            BasicData.User user = new BasicData.User();
            user.emp_no = empno;
            int empid =user.GetEmpId();
            APIReturn apiReturn = new APIReturn();
            if(empid==0)
            {
                apiReturn.status = 204;
                apiReturn.msg = "工号输入错误";
            }
            else
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(empid);
            }
            return apiReturn;
        }
        #endregion

        #region 重置密码
        /// <summary>
        /// 重置密码
        /// </summary>
        /// <param name="empid"></param>
        /// <param name="empno"></param>
        /// <returns></returns>
        [HttpPut("ResetPwd",Name = "ResetPwd")]
        public APIReturn ResetPwd(int empid,string empno)
        {
            APIReturn apiReturn = new APIReturn();

            BasicData.User userinfo = new BasicData.User();
            string res = userinfo.ResetPwd(empid, empno);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "修改完成";
                return apiReturn;
            }
            else
            {
                apiReturn.status = 105;
                apiReturn.msg = res;
                return apiReturn;
            }
        }

        #endregion
    }
}
