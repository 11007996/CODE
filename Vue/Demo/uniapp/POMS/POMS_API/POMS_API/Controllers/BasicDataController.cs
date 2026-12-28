using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using POMS_API.Helper.Services;
using POMS_API.Models;
using System.Data;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static POMS_API.Models.BaseClass;
using static POMS_API.Models.BasicData;
using static POMS_API.Models.RequestClass;

namespace POMS_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasicDataController : Controller
    {
        private readonly ILogger<BasicDataController> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        public BasicDataController(ILogger<BasicDataController> logger, IWebHostEnvironment env)
        {
            _configuration = new ConfigurationBuilder().SetBasePath(Environment.CurrentDirectory).AddJsonFile("appsettings.json").Build();
            DBhelper.mesdbhelper.connString = _configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
            _env = env;
            //_logger.LogInformation("提示");
            //_logger.LogWarning("警告");
            //_logger.LogError("错误");
            //_logger.LogCritical("最高级");
        }


        #region 新增线别
        /// <summary>
        /// 新增线别
        /// </summary>
        /// <param name="lineData">线体实体类</param>
        /// <returns></returns>
        [HttpPost("AddLine", Name = "AddLine")]
        public APIReturn AddLine(BasicData.Line lineData)
        {
            APIReturn apiReturn = new APIReturn();
            string res = string.Empty;
            if (lineData != null)
            {
                res = lineData.AddLine();
                if (res.StartsWith("OK"))
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "新增OK";
                    apiReturn.data.Add(lineData);

                }
                else
                {
                    apiReturn.status = 301;
                    apiReturn.msg = res;
                }
                return apiReturn;
            }
            else
            {
                apiReturn.status = 301;
                apiReturn.msg = "新增线别数据为空";
                return apiReturn;
            }
        }
        #endregion

        # region 获取线别详细信息
        /// <summary>
        /// 获取单个线别详细信息
        /// </summary>
        /// <param name="lineid"></param>
        /// <returns></returns>
        [HttpGet("GetLineDetailsById", Name = "GetLineDetailsById")]
        public APIReturn GetLineDetailsById(string lineid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Line lineData = new BasicData.Line();
            lineData.lineId = Convert.ToInt32(lineid);
            lineData = lineData.GetLineDetailsById();
            if (!string.IsNullOrEmpty(lineData.lineName))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(lineData);
                return apiReturn;
            }
            else
            {
                apiReturn.status = 201;
                apiReturn.msg = "线别未维护";
                return apiReturn;
            }
        }
        #endregion

        # region 获取班别用于线别设置
        /// <summary>
        /// 获取所有班别概况
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetShiftOverview", Name = "GetShiftOverview")]
        public APIReturn GetShiftOverview()
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Shift shift = new BasicData.Shift();
            List<BasicData.Shift> shifts = shift.GetShiftOverview();
            if (shifts.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(shifts);
                return apiReturn;
            }
            else
            {
                apiReturn.status = 201;
                apiReturn.msg = "班别未维护";
                return apiReturn;
            }

        }
        #endregion

        #region 修改线别
        /// <summary>
        /// 修改线别资料
        /// </summary>
        /// <param name="lineData"></param>
        /// <returns></returns>
        [HttpPut("ModifyLine", Name = "ModifyLine")]
        public APIReturn ModifyLine(BasicData.Line lineData)
        {
            APIReturn apiReturn = new APIReturn();
            string res = string.Empty;
            if (lineData != null)
            {
                res = lineData.ModifyLine();
                if (res.StartsWith("OK"))
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "修改OK";
                    apiReturn.data.Add(lineData);

                }
                else
                {
                    apiReturn.status = 301;
                    apiReturn.msg = res;
                }
                return apiReturn;
            }
            else
            {
                apiReturn.status = 301;
                apiReturn.msg = "修改线别数据为空";
                return apiReturn;
            }
        }
        #endregion

        #region 删除线别
        /// <summary>
        /// 删除线别资料
        /// </summary>
        /// <param name="lineid">线别ID</param>
        /// <returns></returns>
        [HttpDelete("DeleteLine", Name = "DeleteLine")]
        public APIReturn DeleteLine(int lineid)
        {
            APIReturn apiReturn = new APIReturn();
            string res = string.Empty;
            BasicData.Line lineData = new BasicData.Line();
            lineData.lineId = lineid;
            res = lineData.DeleteLine();
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "删除OK";
                apiReturn.data.Add(lineData);

            }
            else
            {
                apiReturn.status = 301;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 查询所有线别
        /// <summary>
        /// 查询所有线别
        /// </summary>
        /// <param name="lineName">线别名称</param>
        /// <param name="lineEnabled">线别是否有效</param>
        /// <returns></returns>
        [HttpGet("GetLineAll", Name = "GetLineAll")]
        public APIReturn GetLineAll(string lineName = "", string lineEnabled = "")
        {
            APIReturn apiReturn = new APIReturn();
            TokenService tokenService = new TokenService();
            string jwt = HttpContext.Request.Headers["Authorization"];
            TokenService.ReturnInfo returninfo = tokenService.CheckToken(jwt);
            if (returninfo.status != 0)
            {
                apiReturn.status = returninfo.status;
                apiReturn.msg = returninfo.msg;
                return apiReturn;
            }

            string res = string.Empty;
            List<BasicData.Line> lines = new List<BasicData.Line>();
            try
            {
                BasicData.Line line = new BasicData.Line();
                if (!string.IsNullOrEmpty(lineName))
                {
                    line.lineName = lineName;
                }
                if (!string.IsNullOrEmpty(lineEnabled))
                {
                    line.enabled = lineEnabled;
                }
                lines = line.GetLineAll();
                if (lines.Count > 0)
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "OK";
                    apiReturn.data.Add(lines);
                }
                else
                {
                    apiReturn.status = 201;
                    apiReturn.msg = "线别未维护";
                }
                return apiReturn;
            }
            catch (Exception ex)
            {
                apiReturn.status = 2;
                apiReturn.msg = "线别获取异常，联系IT运维人员";
                return apiReturn;
            }
        }
        #endregion

        #region 查询所有部门
        /// <summary>
        /// 查询所有部门
        /// </summary>
        /// <param name="enabled">是否有效</param>
        /// <returns></returns>
        [HttpGet("GetDepartAll", Name = "GetDepartAll")]
        public APIReturn GetDepartAll(string enabled)
        {
            APIReturn apiReturn = new APIReturn();
            TokenService tokenService = new TokenService();
            string jwt = HttpContext.Request.Headers["Authorization"];
            TokenService.ReturnInfo returninfo = tokenService.CheckToken(jwt);
            if (returninfo.status != 0)
            {
                apiReturn.status = returninfo.status;
                apiReturn.msg = returninfo.msg;
                return apiReturn;
            }

            List<BasicData.Departmant> departmants = new List<BasicData.Departmant>();
            Departmant depart = new Departmant();
            depart.enabled = enabled;
            departmants = depart.GetDepartAll();
            if (departmants.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(departmants);
            }
            else
            {
                apiReturn.status = 202;
                apiReturn.msg = "部门未维护";
            }
            return apiReturn;
        }
        #endregion

        #region 修改部门资料
        /// <summary>
        /// 修改部门资料
        /// </summary>
        /// <param name="depart"></param>
        /// <returns></returns>
        [HttpPut("ModifyDepartById", Name = "ModifyDepartById")]
        public APIReturn ModifyDepartById(BasicData.Departmant depart)
        {
            APIReturn apiReturn = new APIReturn();
            if (depart.departId == 0)
            {
                apiReturn.status = 302;
                apiReturn.msg = "部门ID为空";
                return apiReturn;
            }
            string res = depart.ModifyDepartById();
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 302;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion 

        #region 新增部门
        /// <summary>
        /// 新增部门
        /// </summary>
        /// <param name="depart"></param>
        /// <returns></returns>
        [HttpPost("AddDepart", Name = "AddDepart")]
        public APIReturn AddDepart(BasicData.Departmant depart)
        {
            APIReturn apiReturn = new APIReturn();
            try
            {
                string res = depart.AddDepart();
                if (res.StartsWith("OK"))
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "增加OK";
                    apiReturn.data.Add(res.Split(":")[1]);
                }
                else
                {
                    apiReturn.status = 302;
                    apiReturn.msg = res;
                }
                return apiReturn;
            }
            catch (Exception ex)
            {
                apiReturn.status = 3;
                apiReturn.msg = ex.Message;
                return apiReturn;
            }

        }
        #endregion

        #region 删除部门
        /// <summary>
        /// 删除部门资料
        /// </summary>
        /// <param name="departid"></param>
        /// <returns></returns>
        [HttpDelete("DateleDepart", Name = "DateleDepart")]
        public APIReturn DateleDepart(int departid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Departmant departmant = new BasicData.Departmant();
            departmant.departId = departid;
            try
            {
                string res = departmant.DateleDepart();
                if (res.StartsWith("OK"))
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "删除完成";
                }
                else
                {
                    apiReturn.status = 302;
                    apiReturn.msg = res;
                }
                return apiReturn;
            }
            catch (Exception ex)
            {
                apiReturn.status = 3;
                apiReturn.msg = ex.Message;
                return apiReturn;
            }
        }
        #endregion

        #region 查询员工数据
        /// <summary>
        /// 查询员工信息
        /// </summary>
        /// <param name="empid"></param>
        /// <param name="empno"></param>
        /// <param name="empname"></param>
        /// <param name="enabled"></param>
        /// <returns></returns>
        [HttpGet("GetUsersAll", Name = "GetUsersAll")]
        public APIReturn GetUsersAll(int empid = 0, string empno = "", string empname = "", string enabled = "")
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.User user = new BasicData.User();
            user.emp_id = empid;
            user.emp_no = empno;
            user.emp_name = empname;
            user.enabled = enabled;

            List<BasicData.User> userList = user.GetUsersAll();
            if (userList.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(userList);
            }
            else
            {
                apiReturn.status = 204;
                apiReturn.msg = "未查询到员工数据";
            }
            return apiReturn;
        }
        #endregion

        #region 删除员工数据
        /// <summary>
        /// 删除员工数据
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        [HttpDelete("DeleteUser", Name = "DeleteUser")]
        public APIReturn DeleteUser(int userid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.User user = new BasicData.User();
            user.emp_id = userid;
            string res = user.DeleteUser();
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
            }
            else
            {
                apiReturn.status = 303;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 查询单个员工详情
        /// <summary>
        /// 查询单个员工详情
        /// </summary>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpGet("GetUserById", Name = "GetUserById")]
        public APIReturn GetUserById(int empid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.User user = new BasicData.User();
            user.emp_id = empid;
            user = user.GetUserById();
            if (!string.IsNullOrEmpty(user.emp_no))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(user);
            }
            else
            {
                apiReturn.status = 204;
                apiReturn.msg = "未查询到员工数据";
            }
            return apiReturn;
        }
        #endregion

        #region 修改员工资料
        /// <summary>
        /// 修改员工资料
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPut("UpdateEmp", Name = "UpdateEmp")]
        public APIReturn UpdateEmp(BasicData.User user)
        {
            APIReturn apiReturn = new APIReturn();
            string res = user.UpdateEmp();
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
            }
            else
            {
                apiReturn.status = 303;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 增加员工资料
        /// <summary>
        /// 增加员工资料
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [HttpPost("AddUser", Name = "AddUser")]
        public APIReturn AddUser(BasicData.User user)
        {
            APIReturn apiReturn = new APIReturn();
            string res = user.AddUser();
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 303;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 删除角色
        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="roleid"></param>
        /// <returns></returns>
        [HttpDelete("DeteleRole", Name = "DeteleRole")]
        public APIReturn DeteleRole(int roleid)
        {
            APIReturn apiReturn = new APIReturn();
            Role role = new Role();
            role.role_id = roleid;
            string res = role.DeleteRole();
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 304;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取所有角色
        /// <summary>
        /// 获取所有角色
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetRoleAll", Name = "GetRoleAll")]
        public APIReturn GetRoleAll()
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Role role = new BasicData.Role();
            List<Role> roles = role.GetRoleAll();
            if (roles.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(roles);
            }
            else
            {
                apiReturn.status = 205;
                apiReturn.msg = "无角色数据";
            }
            return apiReturn;
        }
        #endregion

        #region 获取角色权限模块
        /// <summary>
        /// 获取角色权限模块
        /// </summary>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpGet("GetRoleProgram", Name = "GetRoleProgram")]
        public APIReturn GetRoleProgram(int roleid)
        {
            APIReturn apiReturn = new APIReturn();
            Role role = new Role();
            role.role_id = roleid;
            try
            {
                List<BasicData.Role.RoleProgram> programs = role.GetRoleProgram();
                if (programs.Count > 0)
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "OK";
                    apiReturn.data.Add(programs);
                }
                return apiReturn;
            }
            catch (Exception ex)
            {
                apiReturn.status = 2;
                apiReturn.msg = ex.Message;
                return apiReturn;
            }


        }
        #endregion

        #region 获取角色未赋予的权限模块
        /// <summary>
        /// 获取角色未赋予的权限模块
        /// </summary>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpGet("GetRoleNullProgram", Name = "GetRoleNullProgram")]
        public APIReturn GetRoleNullProgram(int roleid)
        {
            APIReturn apiReturn = new APIReturn();
            Role role = new Role();
            role.role_id = roleid;
            try
            {
                List<BasicData.Role.RoleProgram> programs = role.GetRoleNullProgram();
                if (programs.Count > 0)
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "OK";
                    apiReturn.data.Add(programs);
                }
                else
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "此角色没有权限";
                }
                return apiReturn;
            }
            catch (Exception ex)
            {
                apiReturn.status = 2;
                apiReturn.msg = ex.Message;
                return apiReturn;
            }


        }
        #endregion

        #region 新建角色
        /// <summary>
        ///新建角色
        /// </summary>
        /// <param name="addrole"></param>
        /// <returns></returns>
        [HttpPost("AddRole", Name = "AddRole")]
        public APIReturn AddRole(Role_C_List addroles)
        {
            APIReturn apiReturn = new APIReturn();
            Role role = new Role();
            string res = role.AddRole(addroles);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
            }
            else
            {
                apiReturn.status = 304;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 修改角色
        /// <summary>
        /// 修改角色
        /// </summary>
        /// <param name="addroles"></param>
        /// <returns></returns>
        [HttpPut("UpdateRole", Name = "UpdateRole")]
        public APIReturn UpdateRole(Role_C_List addroles)
        {
            APIReturn apiReturn = new APIReturn();
            Role role = new Role();
            string res = role.UpdateRole(addroles);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
            }
            else
            {
                apiReturn.status = 304;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 查询员工角色
        /// <summary>
        /// 查询员工角色
        /// </summary>
        /// <param name="empno"></param>
        /// <param name="empname"></param>
        /// <returns></returns>
        [HttpGet("GetEmpRole", Name = "GetEmpRole")]
        public APIReturn GetEmpRole(string empno = "", string empname = "")
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.EmpRole emprole = new BasicData.EmpRole();
            string res = string.Empty;
            List<RequestClass.EmpRole> emproles = emprole.GetRoleByEmp(out res, empno, empname);
            if (emproles.Count > 0 && res == "OK")
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(emproles);
            }
            else
            {
                apiReturn.status = 0;
                apiReturn.msg = "此员工未维护角色";
            }

            return apiReturn;
        }
        #endregion

        #region 删除员工角色
        /// <summary>
        /// 删除员工角色
        /// </summary>
        /// <param name="deleteEmpRoles"></param>
        /// <returns></returns>
        [HttpDelete("DeleteEmpRole", Name = "DeleteEmpRole")]
        public APIReturn DeleteEmpRole(List<RequestClass.deleteEmpRole> deleteEmpRoles)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.EmpRole empRole = new BasicData.EmpRole();
            string res = empRole.DeleteEmpRole(deleteEmpRoles);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 305;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 查询员工未包含的角色
        /// <summary>
        /// 查询员工未包含的角色
        /// </summary>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpGet("GetEmpNoRole", Name = "GetEmpNoRole")]
        public APIReturn GetEmpNoRole(string empno = "", string empname = "")
        {
            APIReturn apiRetuen = new APIReturn();
            BasicData.EmpRole emprole = new BasicData.EmpRole();
            string res = string.Empty;
            List<RequestClass.EmpRole> empRoles = new List<RequestClass.EmpRole>();
            empRoles = emprole.GetEmpNoRole(out res, empno, empname);
            if (res.StartsWith("OK"))
            {
                if (empRoles.Count > 0)
                {
                    apiRetuen.status = 0;
                    apiRetuen.msg = res;
                    apiRetuen.data.Add(empRoles);
                }
                else
                {
                    apiRetuen.status = 0;
                    apiRetuen.msg = res;
                }
            }
            else
            {
                apiRetuen.status = 207;
                apiRetuen.msg = res;
            }
            return apiRetuen;
        }
        #endregion

        #region 新增员工角色
        /// <summary>
        /// 新增员工角色
        /// </summary>
        /// <returns></returns>
        [HttpPost("AddEmpRole", Name = "AddEmpRole")]
        public APIReturn AddEmpRole(int roleid, int updateempid, string empno = "", string empname = "")
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.EmpRole empRole = new BasicData.EmpRole();
            string res = empRole.AddEmpRole(roleid, updateempid, empno, empname);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 305;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 复制员工角色
        /// <summary>
        /// 复制员工角色
        /// </summary>
        /// <param name="empid">要授权的员工ID</param>
        /// <param name="referempno">权限参考员工工号</param>
        /// <param name="updateempid">修改员工ID</param>
        /// <returns></returns>
        [HttpPost("CopyEmpRole", Name = "CopyEmpRole")]
        public APIReturn CopyEmpRole(int empid, string referempno, int updateempid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.EmpRole empRole = new BasicData.EmpRole();
            string res = empRole.CopyEmpRole(empid, referempno, updateempid);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 305;
            }
            return apiReturn;
        }
        #endregion

        #region 获取所有任务标签
        /// <summary>
        /// 获取所有任务标签
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetTag", Name = "GetTag")]
        public APIReturn GetTag()
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Tag tag = new BasicData.Tag();
            List<BasicData.Tag> tags = tag.GetTag();
            if (tags.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(tags);
            }
            else
            {
                apiReturn.status = 208;
                apiReturn.msg = "未查询到任务标签";
            }
            return apiReturn;
        }
        #endregion

        #region 发布任务
        /// <summary>
        /// 发布任务
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        [HttpPost("PublishTask", Name = "PublishTask")]
        public APIReturn PublishTask(RequestClass.PublicTask Publictask)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Task task = new BasicData.Task();
            string res = task.PublishTask(Publictask);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 307;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取员工发布的任务
        /// <summary>
        /// 获取员工发布的任务
        /// </summary>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpGet("GetTerminateTask", Name = "GetTerminateTask")]
        public APIReturn GetTerminateTask(int empid)
        {
            APIReturn apiReturn = new APIReturn();
            string res = string.Empty;
            BasicData.Task task = new BasicData.Task();
            List<RequestClass.TerminateTask> terminateTasks = task.GetTerminateTask(empid, out res);
            if (terminateTasks.Count > 0 && res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
                apiReturn.data.Add(terminateTasks);
            }
            else if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 214;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 暂停任务
        /// <summary>
        /// 暂停任务
        /// </summary>
        /// <param name="taskid"></param>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpPut("SuapendTask", Name = "SuapendTask")]
        public APIReturn SuapendTask(long taskid, int empid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Task task = new BasicData.Task();
            string res = task.SuapendTask(taskid, empid);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 316;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 启用任务
        /// <summary>
        /// 启用任务
        /// </summary>
        /// <param name="taskid"></param>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpPut("EnableTask", Name = "EnableTask")]
        public APIReturn EnableTask(long taskid, int empid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Task task = new BasicData.Task();
            string res = task.EnableTask(taskid, empid);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 316;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 终止任务
        /// <summary>
        /// 终止任务
        /// </summary>
        /// <param name="taskid"></param>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpPut("EndTask", Name = "EndTask")]
        public APIReturn EndTask(long taskid, int empid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Task task = new BasicData.Task();
            string res = task.EndTask(taskid, empid);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 316;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取群组
        /// <summary>
        /// 获取群组
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetGroups", Name = "GetGroups")]
        public APIReturn GetGroups(int emp_id)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Group group = new BasicData.Group();
            string res = string.Empty;
            List<BasicData.Group> groups = group.GetGroups(emp_id, out res);
            if (res == "OK" && groups.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(groups);
            }
            else if (res == "OK" && groups.Count == 0)
            {
                apiReturn.status = 209;
                apiReturn.msg = "未查询到群组";
            }
            else
            {
                apiReturn.status = 209;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 新建群组
        /// <summary>
        /// 新建群组
        /// </summary>
        /// <param name="group_name"></param>
        /// <param name="emp_id"></param>
        /// <returns></returns>
        [HttpPost("AddGroup", Name = "AddGroup")]
        public APIReturn AddGroup(string group_name, int emp_id)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Group group = new BasicData.Group();
            int groupid = 0;
            string res = group.AddGroup(group_name, emp_id, out groupid);
            if (res == "OK")
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(groupid);
            }
            else
            {
                apiReturn.status = 310;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 通过名称查询群组
        /// <summary>
        /// 通过名称查询群组
        /// </summary>
        /// 只能本人创建的群组，除非权限为最高权限
        /// <param name="group_name">群组名</param>
        /// <param name="emp_id">查询人ID</param>
        /// <param name="funPage">页面模块</param>
        /// <returns></returns>
        [HttpGet("GetGroupByName", Name = "GetGroupByName")]
        public APIReturn GetGroupByName(string group_name, int emp_id, string funPage = "group")
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Group group = new BasicData.Group();
            string res = string.Empty;
            List<BasicData.Group> groups = group.GetGroupByName(group_name, emp_id, funPage, out res);
            if (res == "OK" && groups.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(groups);
            }
            else if (res == "OK" && groups.Count == 0)
            {
                apiReturn.status = 209;
                apiReturn.msg = "未查询到此群组";
            }
            else
            {
                apiReturn.status = 209;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 检查员工创建的群组，防止重名
        /// <summary>
        /// 检查员工创建的群组，防止重名
        /// </summary>
        /// <param name="empid"></param>
        /// <param name="groupname"></param>
        /// <returns></returns>
        [HttpGet("CheckGroupName", Name = "CheckGroupName")]
        public APIReturn CheckGroupName(int empid, string groupname)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Group group = new BasicData.Group();
            string res = group.CheckGroupName(empid, groupname);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 310;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取群组成员
        /// <summary>
        /// 获取群组成员
        /// </summary>
        /// <param name="group_id"></param>
        /// <returns></returns>
        [HttpGet("GetGroupById", Name = "GetGroupById")]
        public APIReturn GetGroupById(int group_id)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Group group = new BasicData.Group();
            string res = string.Empty;
            List<RequestClass.GroupEmp> groupEmps = group.GetGroupById(group_id, out res);
            if (res.StartsWith("OK") && groupEmps.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
                apiReturn.data.Add(groupEmps);
            }
            else if (res.StartsWith("OK") && groupEmps.Count == 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "群组无成员";
            }
            else
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 检查群组是否已用于任务
        /// <summary>
        /// 检查群组是否已用于任务
        /// </summary>
        /// <param name="group_id"></param>
        /// <returns></returns>
        [HttpGet("CheckGroupUsed", Name = "CheckGroupUsed")]
        public APIReturn CheckGroupUsed(int group_id)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Group group = new BasicData.Group();
            string res = string.Empty;
            bool b = group.CheckGroupUsed(group_id, out res);
            if (b)
            {
                if (res.StartsWith("OK"))
                {
                    apiReturn.status = 0;
                    apiReturn.msg = res;
                }
                else
                {
                    apiReturn.status = 210;
                    apiReturn.msg = res;
                }
            }
            else
            {
                apiReturn.status = 209;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 增加群组成员
        /// <summary>
        /// 增加群组成员
        /// </summary>
        /// <param name="groupid"></param>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpPost("AddGroupEmp", Name = "AddGroupEmp")]
        public APIReturn AddGroupEmp(int groupid, int empid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Group group = new BasicData.Group();
            string res = group.AddGroupEmp(groupid, empid);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 删除群组成员
        /// <summary>
        /// 删除群组成员
        /// </summary>
        /// <param name="groupid"></param>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpDelete("DeleteGroupEmp", Name = "DeleteGroupEmp")]
        public APIReturn DeleteGroupEmp(int groupid, int empid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Group group = new BasicData.Group();
            string res = group.DeleteGroupEmp(groupid, empid);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 309;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取当前需完成的任务
        /// <summary>
        /// 获取当前需完成的任务
        /// </summary>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpGet("GetCurTaskByEmp", Name = "GetCurTaskByEmp")]
        public APIReturn GetCurTaskByEmp(int empid)
        {
            APIReturn apiReTurn = new APIReturn();
            BasicData.Task task = new BasicData.Task();

            string res = task.DeriveTask(empid);  //派生任务
            if (res != "OK")
            {
                apiReTurn.status = 311;
                apiReTurn.msg = res;
                return apiReTurn;
            }

            List<RequestClass.GoingTask> goingTasks = task.GetCurTaskByEmp(empid, out res);
            if (res.StartsWith("OK") && goingTasks.Count > 0)
            {
                apiReTurn.status = 0;
                apiReTurn.msg = res;
                apiReTurn.data.Add(goingTasks);
            }
            else if (res.StartsWith("OK") && goingTasks.Count == 0)
            {
                apiReTurn.status = 0;
                apiReTurn.msg = res;
            }
            else
            {
                apiReTurn.status = 211;
                apiReTurn.msg = res;
            }
            return apiReTurn;
        }
        #endregion

        #region 上传任务完成图片
        /// <summary>
        /// 上传任务完成图片
        /// </summary>
        /// <param name="imgs"></param>
        /// <param name="derive_task_id"></param>
        /// <param name="feedback"></param>
        /// <returns></returns>
        [HttpPost("uploadTaskImgServer", Name = "uploadTaskImgServer")]
        async public Task<APIReturn> uploadTaskImgServer(IFormFile TaskImg, [FromForm] long derive_task_id, [FromForm] string feedback)
        {
            APIReturn apiReturn = new APIReturn();
            string accessUrl = string.Empty;
            BasicData.DeriveTask deriveTask = new BasicData.DeriveTask();
            deriveTask.derive_task_id = derive_task_id;
            deriveTask.feedback = feedback;
            string res = await deriveTask.SaveTaskImg(_configuration["FileStorage:UploadPath"], TaskImg, derive_task_id);
            if (res.StartsWith("OK"))
            {
                accessUrl = res.Substring(3);
            }
            else
            {
                apiReturn.status = 312;
                apiReturn.msg = res;
                return apiReturn;
            }

            res = deriveTask.CompleteDeriveTask("img", accessUrl);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
            }
            else
            {
                apiReturn.status = 313;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 无图片完成任务
        /// <summary>
        /// 无图片完成任务
        /// </summary>
        /// <param name="derive_task_id"></param>
        /// <param name="feedback"></param>
        /// <returns></returns>
        [HttpPost("CompleteDeriveTaskNoImg", Name = "CompleteDeriveTaskNoImg")]
        public APIReturn CompleteDeriveTaskNoImg(long derive_task_id, string feedback)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.DeriveTask deriveTask = new BasicData.DeriveTask();
            deriveTask.derive_task_id = derive_task_id;
            deriveTask.feedback = feedback;
            string res = deriveTask.CompleteDeriveTask();
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
            }
            else
            {
                apiReturn.status = 313;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 新增系统公告
        /// <summary>
        /// 新增系统公告
        /// </summary>
        /// <param name="noticeText"></param>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpPost("AddNotice", Name = "AddNotice")]
        public APIReturn AddNotice(string noticeText, int empid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Notice notice = new BasicData.Notice();
            string res = notice.AddNotice(noticeText, empid);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
            }
            else
            {
                apiReturn.status = 314;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 删除系统公告
        /// <summary>
        /// 删除系统公告
        /// </summary>
        /// <param name="noticdid"></param>
        /// <param name="emp"></param>
        /// <param name="funPage"></param>
        /// <returns></returns>
        [HttpDelete("DeleteNotice", Name = "DeleteNotice")]
        public APIReturn DeleteNotice(int noticeid, int empid, string funPage)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Notice notice = new BasicData.Notice();
            string res = notice.DeleteNotice(noticeid, empid, funPage);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
            }
            else
            {
                apiReturn.status = 314;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 修改公告
        /// <summary>
        /// 修改公告
        /// </summary>
        /// <param name="noticeText"></param>
        /// <param name="noticdid"></param>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpPut("UpdateNotice", Name = "UpdateNotice")]
        public APIReturn UpdateNotice(string noticeText, int noticeid, int empid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Notice notice = new BasicData.Notice();
            string res = notice.UpdateNotice(noticeText, noticeid, empid);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
            }
            else
            {
                apiReturn.status = 314;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取所有公告
        /// <summary>
        /// 获取所有公告
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetNotice", Name = "GetNotice")]
        public APIReturn GetNotice()
        {
            APIReturn apiReturn = new APIReturn();
            try
            {
                BasicData.Notice notice = new Notice();
                List<BasicData.Notice> notices = notice.GetNotice();
                if (notices.Count > 0)
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "OK";
                    apiReturn.data.Add(notices);
                }
                else
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "未发布公告";
                }
                return apiReturn;
            }
            catch (Exception ex)
            {
                apiReturn.status = 213;
                apiReturn.msg = ex.Message;
                return apiReturn;
            }
        }
        #endregion

        #region 获取员工所属公告
        /// <summary>
        /// 获取员工所属公告
        /// </summary>
        /// <param name="empid"></param>
        /// <param name="funPage"></param>
        /// <returns></returns>
        [HttpGet("GetNoticeByEmp", Name = "GetNoticeByEmp")]
        public APIReturn GetNoticeByEmp(int empid, string funPage)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Notice notice = new BasicData.Notice();
            string res = string.Empty;
            List<BasicData.Notice> notices = notice.GetNoticeByEmp(empid, funPage, out res);
            if (res.StartsWith("OK") && notices.Count > 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
                apiReturn.data.Add(notices);
            }
            else if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 213;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取单个公告
        /// <summary>
        /// 获取单个公告
        /// </summary>
        /// <param name="noticeid"></param>
        /// <returns></returns>
        [HttpGet("GetNoticeById", Name = "GetNoticeById")]
        public APIReturn GetNoticeById(int noticeid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Notice notice = new BasicData.Notice();
            string res = string.Empty;
            string noticeText = notice.GetNoticeById(noticeid, out res);
            if (res.StartsWith("OK") && noticeText.Length != 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
                apiReturn.data.Add(noticeText);
            }
            else if (res.StartsWith("OK") && noticeText.Length == 0)
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 213;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取员工所有发布的任务
        /// <summary>
        /// 获取员工所有发布的任务
        /// </summary>
        /// <param name="stratTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        [HttpGet("GetTraceMainTask",Name = "GetTraceMainTask")]
        public APIReturn GetTraceMainTask(int empid,DateTime? startTime=null, DateTime? endTime=null)
        {
            APIReturn apiReturn = new APIReturn();
            string res = string.Empty;
            BasicData.Task task = new BasicData.Task();
            List<RequestClass.TraceMainTask> traces = task.GetTraceMainTask(empid, out res, startTime, endTime);
            if (traces.Count > 0 && res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
                apiReturn.data.Add(traces);
            }
            else if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 214;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 通过任务ID获取单个主任务详情
        /// <summary>
        /// 通过任务ID获取单个主任务详情
        /// </summary>
        /// <param name="taskid"></param>
        /// <returns></returns>
        [HttpGet("GetMainTaskById",Name = "GetMainTaskById")]
        public APIReturn GetMainTaskById(long taskid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Task task = new BasicData.Task();
            string res = string.Empty;
            task = task.GetMainTaskById(taskid, out res);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
                apiReturn.data.Add(task);
            }
            else
            {
                apiReturn.status = 214;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取派生任务详细并审核
        /// <summary>
        /// 获取派生任务详细并审核
        /// </summary>
        /// <param name="taskid"></param>
        /// <returns></returns>
        [HttpGet("GetDevireTaskById",Name = "GetDevireTaskById")]
        public APIReturn GetDevireTaskById(long taskid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.DeriveTask task = new BasicData.DeriveTask();
            string res = string.Empty;
            RequestClass.TraceDevireTask deviretask = task.GetDevireTaskById(taskid, out res);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
                apiReturn.data.Add(deviretask);
            }
            else
            {
                apiReturn.status = 216;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion


        #region 获取通过主任务获取派生任务列表
        /// <summary>
        /// 获取通过主任务获取派生任务
        /// </summary>
        /// <param name="taskid"></param>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpGet("GetDeriveTaskByTask", Name = "GetDeriveTaskByTask")]
        public APIReturn GetDeriveTaskByTask(long taskid, DateTime? startTime=null, DateTime? endTime=null)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.DeriveTask task = new BasicData.DeriveTask();
            string res = string.Empty;
            List<RequestClass.TraceDevireTaskDetails> deviretasks = task.GetDeriveTaskByTask(taskid, out res, startTime, endTime);
            if (res.StartsWith("OK") && deviretasks.Count>0)
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
                apiReturn.data.Add(deviretasks);
            }
            else if(res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 216;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion


        #region 审核任务
        /// <summary>
        /// 审核任务
        /// </summary>
        /// <param name="taskid"></param>
        /// <param name="review"></param>
        /// <returns></returns>
        [HttpPut("ReviewDeriveTask",Name = "ReviewDeriveTask")]
        public APIReturn ReviewDeriveTask(long taskid, int review)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.DeriveTask task = new BasicData.DeriveTask();
            string res = task.ReviewDeriveTask(taskid, review);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 317;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion


        #region 拒绝执行任务
        /// <summary>
        /// 拒绝执行任务
        /// </summary>
        /// <param name="taskid"></param>
        /// <param name="feedback"></param>
        /// <returns></returns>
        [HttpPut("RefuseTask",Name = "RefuseTask")]
        public APIReturn RefuseTask(long taskid, string feedback)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.Task task = new BasicData.Task();
            string res = task.RefuseTask(taskid, feedback);
            if (res.StartsWith("OK"))
            {
                apiReturn.status = 0;
                apiReturn.msg = res;
            }
            else
            {
                apiReturn.status = 318;
                apiReturn.msg = res;
            }
            return apiReturn;
        }
        #endregion

        #region 获取可用的排除时间段
        /// <summary>
        /// 获取可用的排除时间段
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetDuringTime",Name = "GetDuringTime")]
        public APIReturn GetDuringTime()
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.DuringTime duringTime = new BasicData.DuringTime();
            List<BasicData.DuringTime> duringTimes = duringTime.GetDuringTime();
            if(duringTimes.Count>0)
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(duringTimes);
            }
            else
            {
                apiReturn.status = 212;
                apiReturn.msg = "获取排除时间段失败";
            }
            return apiReturn;
        }
        #endregion

        #region 获取我的任务数量统计
        /// <summary>
        /// 获取我的任务数量统计
        /// </summary>
        /// <param name="timeRange"></param>
        /// <returns></returns>
        [HttpGet("GetMyTask",Name= "GetMyTask")]
        public APIReturn GetMyTask(int empid,int timeRange)
        {
            APIReturn apiReturn = new APIReturn();
            try
            {
                List<RequestClass.MyTask> mytasks = new List<RequestClass.MyTask>();
                string sSql = "select  TO_CHAR(END_TIME,'MM') MM,TO_CHAR(END_TIME,'WW') WW,TO_CHAR(END_TIME,'DD') DD,case STATUS when 'Ongoing' then '进行中' when 'Complete' then '完成' when 'Refuse' then '拒绝' end as status,NVL(REVIEW, 0) REVIEW from poms.sys_task_derive where emp_id=:empid and END_TIME>sysdate-:timeRange and END_TIME<sysdate";
                var paras = new Dictionary<string, Object>();
                paras.Add("empid", empid);
                paras.Add("timeRange", timeRange);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        RequestClass.MyTask mytask = new RequestClass.MyTask();
                        mytask.mm = int.Parse(dt.Rows[i][0].ToString());
                        mytask.ww = int.Parse(dt.Rows[i][1].ToString());
                        mytask.dd = int.Parse(dt.Rows[i][2].ToString());
                        mytask.status = dt.Rows[i][3].ToString();
                        mytask.review = int.Parse(dt.Rows[i][4].ToString());
                        mytasks.Add(mytask);
                    }
                    apiReturn.status = 0;
                    apiReturn.msg = "OK";
                    apiReturn.data.Add(mytasks);
                }
                else
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "OK";
                }
                return apiReturn;
            }
            catch(Exception ex)
            {
                apiReturn.status = 217;
                apiReturn.msg = ex.Message;
                return apiReturn;
            }
        }
        #endregion

        #region 获取我的发布统计
        /// <summary>
        /// 获取我的发布统计
        /// </summary>
        /// <param name="timeRange"></param>
        /// <returns></returns>
        [HttpGet("GetMyPublish",Name = "GetMyPublish")]
        public APIReturn GetMyPublish(int empid,int timeRange)
        {
            APIReturn apiReturn = new APIReturn();
            try
            {
                List<RequestClass.MyPublish> mypublishs = new List<RequestClass.MyPublish>();
                string sSql = "select TO_CHAR(CREATE_TIME,'MM') MM,TO_CHAR(CREATE_TIME,'WW') WW,TO_CHAR(CREATE_TIME,'DD') DD,case STATUS when 'Create' then '创建' when 'Ongoing' then '进行' when 'Complete' then '完成' when 'Suapend' then '暂停' when 'End' then '终止' end as status,NVL(IMPORTANCE, 0) IMPORTANCE from poms.sys_task where create_emp=:empid and CREATE_TIME>sysdate-:timeRange and CREATE_TIME<sysdate";
                var paras = new Dictionary<string, Object>();
                paras.Add("empid", empid);
                paras.Add("timeRange", timeRange);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        RequestClass.MyPublish mypublish = new RequestClass.MyPublish();
                        mypublish.mm = int.Parse(dt.Rows[i][0].ToString());
                        mypublish.ww = int.Parse(dt.Rows[i][1].ToString());
                        mypublish.dd = int.Parse(dt.Rows[i][2].ToString());
                        mypublish.status = dt.Rows[i][3].ToString();
                        mypublish.importance = int.Parse(dt.Rows[i][4].ToString());
                        mypublishs.Add(mypublish);
                    }
                    apiReturn.status = 0;
                    apiReturn.msg = "OK";
                    apiReturn.data.Add(mypublishs);
                }
                else
                {
                    apiReturn.status = 0;
                    apiReturn.msg = "OK";
                }
                return apiReturn;
            }
            catch (Exception ex)
            {
                apiReturn.status = 217;
                apiReturn.msg = ex.Message;
                return apiReturn;
            }
        }
        #endregion

        #region 获取员工信息卡
        /// <summary>
        /// 获取员工信息卡
        /// </summary>
        /// <param name="empid"></param>
        /// <returns></returns>
        [HttpGet("GetUserCard",Name = "GetUserCard")]
        public APIReturn GetUserCard(int empid)
        {
            APIReturn apiReturn = new APIReturn();
            BasicData.User user = new BasicData.User();
            RequestClass.UserCard userCard = user.GetUserCard(empid);
            if(userCard.emp_no.Equals(""))
            {
                apiReturn.status = 208;
                apiReturn.msg = "无员工信息";
            }
            else
            {
                apiReturn.status = 0;
                apiReturn.msg = "OK";
                apiReturn.data.Add(userCard);
            }
            return apiReturn;
        }
        #endregion
    }
}
