using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Logging;
using Oracle.ManagedDataAccess.Client;
using POMS_API.Helper.Services;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Text;
using static POMS_API.Models.BasicData;
using static POMS_API.Models.RequestClass;

namespace POMS_API.Models
{
    public class BasicData
    {
        /// <summary>
        /// 线体资料
        /// </summary>
        public class Line
        {
            #region 字段
            public int lineId {  get; set; }
            public string lineName {  get; set; }
            public string lineAlias {  get; set; }
            public string lineDesc {  get; set; }
            public int empId {  get; set; }
            public string enabled{  get; set; }
            public string remark{  get; set; }
            public int shiftid { get; set; }   //白夜班ID
            public string shiftName { get; set; }   //白夜班
            #endregion

            //新增线体里检查数据
            private string checkAddInfo()
            {
                string res = "OK";
                if(string.IsNullOrEmpty( this.lineName))
                {
                    res = "线体名称不能为空";
                    return res;
                }
                string sSql = "select 1 from poms.sys_line where LINE_NAME=:line";
                var paras = new Dictionary<string, Object>();
                paras.Add("line", this.lineName);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if (dt.Rows.Count > 0) 
                {
                    res = "线体名称重复，请修改";
                    return res;
                }
                return res;
            }

            /// 新增线体
            public string AddLine()
            {
                string res = checkAddInfo();
                if(res!= "OK")
                {
                    return res;
                }
                try
                {
                    var sqlParams = new Dictionary<string, Object>();
                    sqlParams.Add("TFIELD", "LINE_ID");
                    sqlParams.Add("TTABLE", "poms.sys_line");
                    sqlParams.Add("TNUM", 5);
                    sqlParams.Add("TRES", "1111111111111111111111111111111");
                    sqlParams.Add("T_MAXID", "111111111111");
                    Dictionary<string, object> results = DBhelper.mesdbhelper.ExecuteStoreProc("POMS.POMS_GET_MAXID", sqlParams);
                    res = results["TRES"].ToString();
                    string maxid = string.Empty;
                    if(res == "OK")
                    {
                        res = results["T_MAXID"].ToString();
                        this.lineId =Convert.ToInt32(res);
                    }
                    else
                    {
                        return res;
                    }

                    string sSql = "insert into poms.sys_line(LINE_ID,LINE_NAME,LINE_ALIAS,LINE_DESC,UPDATE_EMPID,ENABLED,REMARK,SHIFT_ID)values(:lineId,:lineName,:lineAlias,:lineDesc,:empId,:enabled,:remark,:shiftid)";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("lineId", this.lineId);
                    paras.Add("lineName", this.lineName);
                    paras.Add("lineAlias", this.lineAlias);
                    paras.Add("lineDesc", this.lineDesc);
                    paras.Add("empId", this.empId);
                    paras.Add("enabled", this.enabled);
                    paras.Add("remark", this.remark);
                    paras.Add("shiftid", this.shiftid);
                    DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    return "OK";
                }
                catch(Exception ex)
                {
                    return ex.Message;
                }
            }


            /// 获取线体基本信息(初步设计用于显示线别页面)
            public Line GetLineById()
            {
                Line line = new Line();
                string sSql = "select LINE_NAME,LINE_ALIAS,LINE_DESC from poms.sys_line where LINE_ID=:lineId";
                var paras = new Dictionary<string, Object>();
                paras.Add("lineId", this.lineId);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if(dt.Rows.Count > 0)
                {
                    line = new Line();
                    line.lineId = this.lineId;
                    line.lineName = dt.Rows[0][0].ToString();
                    line.lineAlias = dt.Rows[0][1].ToString();
                    line.lineDesc = dt.Rows[0][2].ToString();
                    return line;
                }
                else
                {
                    return line;
                }
            }


            /// 获取线体详细信息(初步设计用于显示线别设置页面)
            public Line GetLineDetailsById()
            {
                Line line = new Line();
                string sSql = "select  a.LINE_ID,a.LINE_NAME,a.LINE_ALIAS,a.LINE_DESC,a.ENABLED,a.REMARK,b.SHIFT_ID,b.SHIFT_NAME from poms.sys_line a,poms.sys_shift b where a.shift_id=b.shift_id(+) and a.line_id=:lineId";
                var paras = new Dictionary<string, Object>();
                paras.Add("lineId", this.lineId);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    line.lineId = this.lineId;
                    line.lineName = dt.Rows[0]["LINE_NAME"].ToString();
                    line.lineAlias = dt.Rows[0]["LINE_ALIAS"].ToString();
                    line.lineDesc = dt.Rows[0]["LINE_DESC"].ToString();
                    line.enabled = dt.Rows[0]["ENABLED"].ToString();
                    line.remark = dt.Rows[0]["REMARK"].ToString();
                    line.shiftid = dt.Rows[0]["SHIFT_ID"].ToString()==string.Empty ?0: Convert.ToInt32(dt.Rows[0]["SHIFT_ID"].ToString());
                    line.shiftName = dt.Rows[0]["SHIFT_NAME"].ToString();
                    return line;
                }
                else
                {
                    return line;
                }
            }

            //修改线体
            public string ModifyLine()
            {
                string res = "OK";
                if (string.IsNullOrEmpty(this.lineName))
                {
                    res = "线体名称不能为空";
                    return res;
                }
                if(this.lineId == 0)
                {
                    res = "线体ID为空，修改异常";
                    return res;
                }
                try
                {
                    string sSql = "update poms.SYS_LINE set LINE_NAME=:linename,LINE_ALIAS=:linealias,LINE_DESC=:linedesc,UPDATE_EMPID=:empid,UPDATE_TIME=sysdate,ENABLED=:enabled,REMARK=:remark,SHIFT_ID=:shiftid where LINE_ID=:lineid";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("linename", this.lineName);
                    paras.Add("linealias", this.lineAlias);
                    paras.Add("linedesc", this.lineDesc);
                    paras.Add("empid", this.empId);
                    paras.Add("enabled", this.enabled);
                    paras.Add("remark", this.remark);
                    paras.Add("shiftid", this.shiftid);
                    paras.Add("lineid", this.lineId);
                    DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    return res;
                }
                catch (Exception ex)
                {
                    res = ex.Message;
                    return res;
                }
                
            }


            //删除线体
            public string DeleteLine()
            {
                string res = "OK";
                if (this.lineId == 0)
                {
                    res = "线别ID为空";
                }
                else
                {
                    try
                    {
                        string sSql = "delete from poms.SYS_LINE where LINE_ID=:lineid";
                        var paras = new Dictionary<string, Object>();
                        paras.Add("lineid", this.lineId);
                        DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                        res = "OK";
                    }
                    catch (Exception ex) 
                    {
                        res = ex.Message;
                    }
                }
                return res;
            }


            //查询所有线体
            public List<Line> GetLineAll()
            {
                StringBuilder strbSql = new StringBuilder();
                strbSql.Append("select LINE_ID,LINE_NAME,LINE_ALIAS,LINE_DESC from poms.SYS_LINE where 1=1");
                var paras = new Dictionary<string, Object>();
                if (!string.IsNullOrEmpty(this.lineName))
                {
                    strbSql.Append(" and LINE_NAME=:linename");
                    paras.Add("linename", this.lineName);
                }
                if (!string.IsNullOrEmpty(this.enabled))
                {
                    strbSql.Append(" and ENABLED=:lineenabled");
                    paras.Add("lineenabled", this.enabled);
                }

                DataTable dt;
                if (paras.Count > 0)
                {
                    dt = DBhelper.mesdbhelper.ExecuteSQLList(strbSql.ToString(), paras).Tables[0];
                }
                else
                {
                    dt = DBhelper.mesdbhelper.ExecuteDataTable(strbSql.ToString());
                }
                List<Line> lines = new List<Line>();
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        Line line = new Line();
                        line.lineId = int.Parse(dt.Rows[i][0].ToString());
                        line.lineName = dt.Rows[i][1].ToString();
                        line.lineAlias = dt.Rows[i][2].ToString();
                        line.lineDesc = dt.Rows[i][3].ToString();
                        lines.Add(line);
                    }
                    return lines;
                }
                else
                {
                    return lines;
                }
            }
        }
        /// <summary>
        /// 班别资料
        /// </summary>
        public class Shift
        {
            #region 班别
            public int shiftid { set; get; }
            public string shiftName { set; get; }
            #endregion

            public List<Shift> GetShiftOverview()
            {
                List<Shift> shiftList = new List<Shift>();
                string sSql = "select SHIFT_ID,SHIFT_NAME from poms.sys_shift where ENABLED='Y'";
                DataTable dt = DBhelper.mesdbhelper.ExecuteDataTable(sSql);
                if(dt.Rows.Count>0)
                {
                    for(int i = 0;i<dt.Rows.Count;i++)
                    {
                        Shift shift = new Shift();
                        shift.shiftid =Convert.ToInt32(dt.Rows[i][0].ToString());
                        shift.shiftName = dt.Rows[i][1].ToString();
                        shiftList.Add(shift);
                    }
                    return shiftList;
                }
                else
                {
                    return shiftList;
                }
            }
        }

        /// <summary>
        /// 部门资料
        /// </summary>
        public class Departmant
        {
            public int departId { set; get; }
            public string departCode { set; get; }
            public string departName { set; get; }
            public string enabled { set; get; }
            public int update_empid { set; get; }

            //获取所有部门
            public List<Departmant> GetDepartAll()
            {
                List<Departmant> departmants = new List<Departmant>();
                string sSql = "select DEPART_ID,DEPART_CODE,DEPART_NAME,ENABLED from poms.sys_depart where enabled=:enabled";
                var paras = new Dictionary<string, Object>();
                paras.Add("enabled", this.enabled);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if(dt.Rows.Count>0)
                {
                    
                    for (int i = 0;i< dt.Rows.Count; i++)
                    {
                        Departmant depart = new Departmant();
                        depart.departId =int.Parse(dt.Rows[i][0].ToString());
                        depart.departCode = dt.Rows[i][1].ToString();
                        depart.departName = dt.Rows[i][2].ToString();
                        depart.enabled = dt.Rows[i][3].ToString();
                        departmants.Add(depart);
                    }
                }
                return departmants;
            }

            //修改部门
            public string ModifyDepartById()
            {
                string res = "OK";
                if(this.departId ==0)
                {
                    res = "部门ID为空";
                    return res;
                }
                try
                {
                    string sSql = "update poms.sys_depart set DEPART_CODE=:code,DEPART_NAME=:name,ENABLED=:enabled,UPDATE_TIME=sysdate,UPDATE_EMPID=:emp where DEPART_ID=:departid";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("code", this.departCode);
                    paras.Add("name", this.departName);
                    paras.Add("enabled", this.enabled);
                    paras.Add("emp", this.update_empid);
                    paras.Add("departid", this.departId);
                    DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    return res;
                }
                catch(Exception ex)
                {
                    res = ex.Message;
                    return res;
                }
            }

            //新增线体
            public string AddDepart()
            {
                string res = "OK";
                if(string.IsNullOrEmpty(this.departName))
                {
                    res = "部门名称不能为空";
                    return res;
                }
                if(string.IsNullOrEmpty(this.enabled))
                {
                    res = "是否启用不能为空";
                    return res;
                }
                if (string.IsNullOrEmpty(this.departCode))
                {
                    res = "部门代码不能为空";
                    return res;
                }
                try
                {
                    string sSql = "select 1 from poms.sys_depart where DEPART_CODE=:code or DEPART_NAME=:name";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("code", this.departCode);
                    paras.Add("name", this.departName);
                    DataTable dt= DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        res = "部门代码或部门名称重复";
                        return res;
                    }

                    var sqlParams = new Dictionary<string, Object>();
                    sqlParams.Add("TFIELD", "DEPART_ID");
                    sqlParams.Add("TTABLE", "poms.sys_depart");
                    sqlParams.Add("TNUM", 5);
                    sqlParams.Add("TRES", "1111111111111111111111111111111");
                    sqlParams.Add("T_MAXID", "111111111111");
                    Dictionary<string, object> results = DBhelper.mesdbhelper.ExecuteStoreProc("POMS.POMS_GET_MAXID", sqlParams);
                    res = results["TRES"].ToString();
                    if (res == "OK")
                    {
                        this.departId = Convert.ToInt32(results["T_MAXID"].ToString());
                    }
                    else
                    {
                        return res;
                    }

                    sSql = "insert into poms.sys_depart(DEPART_ID,DEPART_CODE,DEPART_NAME,ENABLED,UPDATE_TIME,UPDATE_EMPID)values(:id,:code,:name,'Y',sysdate,:empid)";
                    paras.Clear();
                    paras.Add("id", this.departId);
                    paras.Add("code", this.departCode);
                    paras.Add("name", this.departName);
                    paras.Add("empid", this.update_empid);
                    DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    return res +":"+ this.departId;
                }
                catch(Exception ex)
                {
                    res = ex.Message;
                    return res;
                }
            }

            public string DateleDepart()
            {
                string res = "OK";
                if(this.departId == 0)
                {
                    res = "部门ID不能为空";
                    return res;
                }
                try
                {
                    string sSql = "delete from poms.sys_depart where DEPART_ID=:departid";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("departid", this.departId);
                    DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    return res;
                }
                catch (Exception ex)
                {
                    res = ex.Message;
                    return res;
                }
            }
        }

        /// <summary>
        /// 用户资料
        /// </summary>
        public class User
        {
            #region 字段
            public int emp_id { set; get; }
            public string emp_no { set; get; }
            public string emp_name { set; get; }
            public string enabled { set; get; }
            public int update_empid { set; get; }
            public int shift_id { set; get; }
            //public string shift_name { set; get; }
            public int depart_id { set; get; }
            public string depart_code { set; get; }
            public string email { set; get; }
            public string remark { set; get; }
            public int line_id { set; get; }
            //public string line_name { set; get; }
            #endregion

            //查询所有的员工信息
            public List<User> GetUsersAll()
            {
                List<User> users = new List<User>();
                StringBuilder strb = new StringBuilder();
                strb.Append("SELECT a.EMP_ID,a.EMP_NO,a.EMP_NAME,b.DEPART_CODE FROM POMS.SYS_EMP a,poms.sys_depart b where a.depart_id=b.depart_id(+) and 1=1 ");
                var paras = new Dictionary<string, Object>();
                if (this.emp_id!=0)
                {
                    strb.Append(" and a.emp_id=:empid ");
                    paras.Add("empid", this.emp_id);
                }
                if (!string.IsNullOrEmpty(this.emp_no))
                {
                    strb.Append(" and a.emp_no=:empno ");
                    paras.Add("empno", this.emp_no);
                }
                if(!string.IsNullOrEmpty(this.emp_name))
                {
                    strb.Append(" and a.EMP_NAME=:empname ");
                    paras.Add("empname", this.emp_name);
                }
                if (!string.IsNullOrEmpty(this.enabled))
                {
                    strb.Append(" and a.enabled=:enabled ");
                    paras.Add("enabled", this.enabled);
                }
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(strb.ToString(), paras).Tables[0];
                if(dt.Rows.Count>0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        User user = new User();
                        user.emp_id =int.Parse(dt.Rows[i][0].ToString());
                        user.emp_no = dt.Rows[i][1].ToString();
                        user.emp_name = dt.Rows[i][2].ToString();
                        user.depart_code = dt.Rows[i][3].ToString();
                        users.Add(user);
                    }
                }
                return users;
            }

            //删除员工
            public string DeleteUser()
            {
                string res = "OK";
                if(this.emp_id == 0)
                {
                    res = "员工ID为空";
                    return res;
                }
                string sSql = "select 1 from poms.sys_emp where emp_id=:emp";
                var paras = new Dictionary<string, Object>();
                paras.Add("emp", this.emp_id);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if(dt.Rows.Count>0)
                {
                    var sqlParams = new Dictionary<string, Object>();
                    sqlParams.Add("empid", this.emp_id);
                    sqlParams.Add("res", "1111111111111111111111111111111");
                    Dictionary<string, object> results = DBhelper.mesdbhelper.ExecuteStoreProc("POMS.p_delete_emp", sqlParams);
                    res = results["res"].ToString();
                    
                    return res;
                }
                else
                {
                    res = "此员工不存在";
                    return res;
                }
            }

            //查询单个员工
            public User GetUserById()
            {
                User user = new User();
                if (this.emp_id == 0)
                {
                    return user;
                }
                string sSql = "select EMP_ID,EMP_NO,EMP_NAME,ENABLED,SHIFT_ID,DEPART_ID,EMAIL,REMARK,LINE_ID from poms.sys_emp where emp_id=:emp";
                var paras = new Dictionary<string, Object>();
                paras.Add("emp", this.emp_id);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if(dt.Rows.Count>0)
                {
                    user.emp_id = int.Parse(dt.Rows[0][0].ToString());
                    user.emp_no = dt.Rows[0][1].ToString();
                    user.emp_name = dt.Rows[0][2].ToString();
                    user.enabled = dt.Rows[0][3].ToString();
                    user.shift_id = string.IsNullOrEmpty(dt.Rows[0][4].ToString()) ? 0 : int.Parse(dt.Rows[0][4].ToString());
                    user.depart_id = string.IsNullOrEmpty(dt.Rows[0][5].ToString()) ? 0 : int.Parse(dt.Rows[0][5].ToString());
                    user.email = dt.Rows[0][6].ToString();
                    user.remark = dt.Rows[0][7].ToString();
                    user.line_id =string.IsNullOrEmpty(dt.Rows[0][8].ToString())?0: int.Parse(dt.Rows[0][8].ToString());
                }
                return user;
            }

            //修改员工资料
            public string UpdateEmp()
            {
                string res = "OK";
                if(this.emp_id==0)
                {
                    res = "员工ID为空";
                    return res;
                }
                if(string.IsNullOrEmpty(this.emp_no))
                {
                    res = "工号为空";
                    return res;
                }
                if(string.IsNullOrEmpty(this.emp_name))
                {
                    res = "姓名为空";
                    return res;
                }
                try
                {
                    string sSql = "update poms.sys_emp set EMP_NO=:empno,EMP_NAME=:name,ENABLED=:enabled,UPDATE_USERID=:updateuser,update_time=sysdate,SHIFT_ID=:shift,DEPART_ID=:depart,EMAIL=:email,REMARK=:remark,LINE_ID=:line where EMP_ID=:emp";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("empno", this.emp_no);
                    paras.Add("name", this.emp_name);
                    paras.Add("enabled", this.enabled);
                    paras.Add("updateuser", this.update_empid);
                    paras.Add("shift", this.shift_id);
                    paras.Add("depart", this.depart_id);
                    paras.Add("email", this.email);
                    paras.Add("remark", this.remark);
                    paras.Add("line", this.line_id);
                    paras.Add("emp", this.emp_id);
                    DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    return res;
                }
                catch(Exception ex)
                {
                    return ex.Message;
                }
                ;
            }

            //新增员工资料
            public string AddUser()
            {
                string res = "OK";
                if(string.IsNullOrEmpty(this.emp_no))
                {
                    res = "员工ID为空";
                    return res;
                }
                if(string.IsNullOrEmpty(this.emp_name))
                {
                    res = "员工姓名为空";
                    return res;
                }
                if(string.IsNullOrEmpty(this.enabled) || (this.enabled!="Y" && this.enabled!="N"))
                {
                    res = "员工有效信息错误";
                    return res;
                }
                try
                {
                    var sqlParams = new Dictionary<string, Object>();
                    sqlParams.Add("TFIELD", "EMP_ID");
                    sqlParams.Add("TTABLE", "poms.sys_emp");
                    sqlParams.Add("TNUM", 8);
                    sqlParams.Add("TRES", "1111111111111111111111111111111");
                    sqlParams.Add("T_MAXID", "111111111111");
                    Dictionary<string, object> results = DBhelper.mesdbhelper.ExecuteStoreProc("POMS.POMS_GET_MAXID", sqlParams);
                    res = results["TRES"].ToString();
                    if (res == "OK")
                    {
                        this.emp_id = Convert.ToInt32(results["T_MAXID"].ToString());
                    }
                    else
                    {
                        return res;
                    }
                    UserService userService = new UserService();
                    string HashPassword = userService.GetHashPassword("1234abcd");
                    string sSql = "insert into poms.sys_emp(EMP_ID,EMP_NO,EMP_NAME,UPDATE_USERID,ENABLED,SHIFT_ID,DEPART_ID,CHANGE_PW_TIME,PASSWD,EMAIL,REMARK,LINE_ID)values(:empid,:empno,:empname,:updateuser,:enabled,:shift,:depart,sysdate,:pwd,:email,:remark,:line)";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("empid", this.emp_id);
                    paras.Add("empno", this.emp_no);
                    paras.Add("empname", this.emp_name);
                    paras.Add("updateuser", this.update_empid);
                    paras.Add("enabled", this.enabled);
                    paras.Add("shift", this.shift_id);
                    paras.Add("depart", this.depart_id);
                    paras.Add("pwd", HashPassword);
                    paras.Add("email", this.email);
                    paras.Add("remark", this.email);
                    paras.Add("line", this.line_id);
                    DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    return "OK";
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }

            public string changePwd(int empid, string empno,string hashpwd)
            {
                string res = "OK";
                try
                {
                    string sSql = "SELECT 1 FROM POMS.SYS_EMP where EMP_ID=:empid and EMP_NO=:empno";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("empid", empid);
                    paras.Add("empno", empno);
                    DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count == 0)
                    {
                        res = "员工不存在";
                        return res;
                    }
                    if (string.IsNullOrEmpty(hashpwd))
                    {
                        res = "哈希密码错误";
                        return res;
                    }

                    sSql = "update POMS.SYS_EMP set PASSWD=:pwd,CHANGE_PW_TIME=sysdate where EMP_ID=:empid and EMP_NO=:empno";
                    paras.Clear();
                    paras.Add("pwd", hashpwd);
                    paras.Add("empid", empid);
                    paras.Add("empno", empno);
                    DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    return res;
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }

            public string ResetPwd(int empid, string empno)
            {
                string res = "OK";
                try
                {
                    string sSql = "SELECT 1 FROM POMS.SYS_EMP where EMP_ID=:empid and EMP_NO=:empno";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("empid", empid);
                    paras.Add("empno", empno);
                    DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count == 0)
                    {
                        res = "员工不存在";
                        return res;
                    }

                    UserService userService = new UserService();
                    string HashPassword = userService.GetHashPassword("1234abcd");
                    sSql = "update POMS.SYS_EMP set PASSWD=:pwd,CHANGE_PW_TIME=sysdate where EMP_ID=:empid and EMP_NO=:empno";
                    paras.Clear();
                    paras.Add("pwd", HashPassword);
                    paras.Add("empid", empid);
                    paras.Add("empno", empno);
                    DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    return res;
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
            }

            public int GetEmpId()
            {
                int empid = 0;
                string sSql = "select emp_id from poms.sys_emp where emp_no=:empno";
                var paras = new Dictionary<string, Object>();
                paras.Add("empno", this.emp_no);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if(dt.Rows.Count>0)
                {
                    empid = int.Parse(dt.Rows[0][0].ToString());
                }
                return empid;
            }
        }

        /// <summary>
        /// 角色资料
        /// </summary>
        public class Role
        {
            #region 字段
            public int role_id { set; get; }
            public string role_name { set; get; }
            public string program_code { set; get; }
            public string enabled { set; get; }
            public int authority_level { set; get; }
            #endregion

            //角色包含的程序模块
            public struct RoleProgram
            {
                public string program_code { set; get; }
                public string fun_cn { set; get; }
                public int authority_level { set; get; }
            }

            //删除角色资料
            public string DeleteRole()
            {
                string res = "OK";
                if (this.role_id == 0)
                {
                    res = "角色ID为空";
                    return res;
                }
                string sSql = @"declare begin delete from POMS.SYS_ROLE where ROLE_ID=:role; delete from POMS.sys_role_emp where ROLE_ID=:role; end;";
                var paras = new Dictionary<string, Object>();
                paras.Add("role", this.role_id);
                DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                return "OK";

            }

            //查询所有的角色
            public List<Role> GetRoleAll()
            {
                List <Role> roles = new List<Role>();
                string sSql = "SELECT distinct ROLE_ID,ROLE_NAME FROM POMS.SYS_ROLE where ENABLED='Y'";
                DataTable dt = DBhelper.mesdbhelper.ExecuteDataTable(sSql);
                if(dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        Role role = new Role();
                        role.role_id = int.Parse(dt.Rows[i][0].ToString());
                        role.role_name = dt.Rows[i][1].ToString();
                        roles.Add(role);
                    }
                }
                return roles;
            }

            //获取角色包含的程序模块
            public List<RoleProgram> GetRoleProgram()
            {
                List < RoleProgram > rolePrograms = new List<RoleProgram>();
                string sSql = "SELECT a.PROGRAM_CODE,b.FUN_CN,a.AUTHORITY_LEVEL FROM POMS.SYS_ROLE a,poms.sys_program b where a.PROGRAM_CODE=b.PROGRAM_CODE(+) and a.enabled='Y' and b.enabled='Y' and FUN_PAGE is not null and a.role_id=:role order by a.PROGRAM_CODE";
                var paras = new Dictionary<string, Object>();
                paras.Add("role", this.role_id);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if(dt.Rows.Count>0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        RoleProgram roleProgram = new RoleProgram();
                        roleProgram.program_code = dt.Rows[i][0].ToString();
                        roleProgram.fun_cn = dt.Rows[i][1].ToString();
                        roleProgram.authority_level = int.Parse(dt.Rows [i][2].ToString());
                        rolePrograms.Add(roleProgram);
                    }
                }
                return rolePrograms;
            }

            //获取角色未包含的程序模块
            public List<RoleProgram> GetRoleNullProgram()
            {
                List<RoleProgram> rolePrograms = new List<RoleProgram>();
                string sSql = "SELECT a.PROGRAM_CODE,a.FUN_CN from poms.sys_program a,(SELECT PROGRAM_CODE,ENABLED FROM POMS.SYS_ROLE WHERE enabled='Y' AND role_id=:role) B WHERE a.program_code=b.program_code(+) AND A.ENABLED=B.ENABLED(+) AND a.FUN_PAGE is not null AND B.PROGRAM_CODE IS NULL ORDER BY a.PROGRAM_CODE";
                var paras = new Dictionary<string, Object>();
                paras.Add("role", this.role_id);
                DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        RoleProgram roleProgram = new RoleProgram();
                        roleProgram.program_code = dt.Rows[i][0].ToString();
                        roleProgram.fun_cn = dt.Rows[i][1].ToString();
                        rolePrograms.Add(roleProgram);
                    }
                }
                return rolePrograms;
            }

            //新建角色资料
            public string AddRole(Role_C_List roles)
            {
                string res = "OK";
                if(roles.roleid != -99)
                {
                    res = "数据roleid错误";
                    return res;
                }
                if(string.IsNullOrEmpty(roles.rolename))
                {
                    res = "角色名称为空";
                    return res;
                }
                if(roles.addroles.Count==0)
                {
                    res = "未设置角色权限模块";
                    return res;
                }

                try
                {
                    string sSql = "SELECT 1 FROM POMS.SYS_ROLE where ROLE_NAME=:name and rownum=1";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("name", roles.rolename);
                    DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        res = "角色名称已存在,请修改名称";
                        return res;
                    }

                    var sqlParams = new Dictionary<string, Object>();
                    sqlParams.Add("TFIELD", "ROLE_ID");
                    sqlParams.Add("TTABLE", "POMS.SYS_ROLE");
                    sqlParams.Add("TNUM", 5);
                    sqlParams.Add("TRES", "1111111111111111111111111111111");
                    sqlParams.Add("T_MAXID", "111111111111");
                    Dictionary<string, object> results = DBhelper.mesdbhelper.ExecuteStoreProc("POMS.POMS_GET_MAXID", sqlParams);
                    res = results["TRES"].ToString();
                    if (res == "OK")
                    {
                        roles.roleid = Convert.ToInt32(results["T_MAXID"].ToString());
                    }
                    else
                    {
                        return res;
                    }

                    sSql = "insert into POMS.SYS_ROLE(ROLE_ID,ROLE_NAME,PROGRAM_CODE,ENABLED,AUTHORITY_LEVEL,UPDATD_TIME,UPDATE_EMP)values(:roleid,:rolename,:programcode,'Y',:rolelevel,sysdate,:emp)";
                    for (int i = 0; i < roles.addroles.Count; i++) 
                    {
                        paras.Clear();
                        paras.Add("roleid", roles.roleid);
                        paras.Add("rolename", roles.rolename);
                        paras.Add("programcode", roles.addroles[i].code);
                        paras.Add("rolelevel", roles.addroles[i].level);
                        paras.Add("emp", roles.updateemp);
                        DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    }
                    return res;
                }
                catch (Exception ex)
                {
                    res = ex.Message;
                    return res;
                }

            }

            //修改角色资料
            public string UpdateRole(Role_C_List roles)
            {
                string res = "OK";
                try
                {
                    string sSql = "SELECT 1 FROM POMS.SYS_ROLE where ROLE_ID=:roleid and ROLE_NAME=:rolename and rownum =1";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("roleid", roles.roleid);
                    paras.Add("rolename", roles.rolename);
                    DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count == 0)
                    {
                        res = "此角色不存在";
                        return res;
                    }
                    for (int i = 0; i < roles.addroles.Count; i++)
                    {
                        if (roles.addroles[i].useed)
                        {
                            sSql = "insert into POMS.SYS_ROLE(ROLE_ID,ROLE_NAME,PROGRAM_CODE,ENABLED,AUTHORITY_LEVEL,UPDATD_TIME,UPDATE_EMP)values(:roleid,:rolename,:programcode,'Y',:rolelevel,sysdate,:emp)";
                            paras.Clear();
                            paras.Add("roleid", roles.roleid);
                            paras.Add("rolename", roles.rolename);
                            paras.Add("programcode", roles.addroles[i].code);
                            paras.Add("rolelevel", roles.addroles[i].level);
                            paras.Add("emp", roles.updateemp);
                            DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                        }
                        else
                        {
                            sSql = "delete from POMS.SYS_ROLE where ROLE_ID =:roleid and ROLE_NAME =:rolename and PROGRAM_CODE=:programcode";
                            paras.Clear();
                            paras.Add("roleid", roles.roleid);
                            paras.Add("rolename", roles.rolename);
                            paras.Add("programcode", roles.addroles[i].code);
                            DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                        }
                    }
                    return res;
                }
                catch (Exception ex)
                {
                    res = ex.Message;
                    return res;
                }
            }
        }

        /// <summary>
        /// 员工角色资料
        /// </summary>
        public class EmpRole
        {
            #region 字段
            public int role_id { set; get; }
            public int emp_id { set; get; }
            public int update_empid { set; get; }
            #endregion

            public List<RequestClass.EmpRole> GetRoleByEmp(out string res,string empno = "", string empname = "")
            {
                List<RequestClass.EmpRole> roleList = new List<RequestClass.EmpRole>();

                //两个参数必须有且仅有一个为空
                if ((!string.IsNullOrEmpty(empno) && !string.IsNullOrEmpty(empname)) || (string.IsNullOrEmpty(empno) && string.IsNullOrEmpty(empname)))
                {
                    res = "参数必须有且仅有一个为空";
                    return roleList;
                }

                if (!string.IsNullOrEmpty(empno))
                {
                    string sSql = "select 1 from POMS.SYS_EMP where EMP_NO=:empno";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("empno", empno);
                    DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if(dt.Rows.Count==0)
                    {
                        res = "此员工不存在";
                        return roleList;
                    }


                    sSql = "select b.ROLE_ID,c.ROLE_NAME,a.emp_id from poms.sys_emp a,poms.sys_role_emp b,(select distinct ROLE_ID,ROLE_NAME from POMS.SYS_ROLE WHERE enabled='Y') c where a.emp_id=b.emp_id and b.role_id=c.role_id(+) and a.enabled='Y' and a.emp_no=:empno";
                    dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            RequestClass.EmpRole empRole = new RequestClass.EmpRole();
                            empRole.role_id = int.Parse(dt.Rows[i][0].ToString());
                            empRole.role_name = dt.Rows[i][1].ToString();
                            empRole.emp_id = int.Parse(dt.Rows[i][2].ToString());
                            roleList.Add(empRole);
                        }
                    }
                    res = "OK";
                    return roleList;
                }
                else if (!string.IsNullOrEmpty(empname))
                {
                    string sSql = "select 1 from POMS.SYS_EMP where EMP_NAME=:empname";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("empname", empname);
                    DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count == 0)
                    {
                        res = "此员工不存在";
                        return roleList;
                    }
                    else if(dt.Rows.Count > 1)
                    {
                        res = "此员工重名，请切换工号查询";
                        return roleList;
                    }


                        sSql = "select b.ROLE_ID,c.ROLE_NAME,a.emp_id from poms.sys_emp a,poms.sys_role_emp b,(select distinct ROLE_ID,ROLE_NAME from POMS.SYS_ROLE WHERE enabled='Y') c where a.emp_id=b.emp_id and b.role_id=c.role_id(+) and a.enabled='Y' and a.emp_name=:empname";
                    paras.Clear();
                    paras.Add("empname", empname);
                    dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            RequestClass.EmpRole empRole = new RequestClass.EmpRole();
                            empRole.role_id = int.Parse(dt.Rows[i][0].ToString());
                            empRole.role_name = dt.Rows[i][1].ToString();
                            empRole.emp_id = int.Parse(dt.Rows[i][2].ToString());
                            roleList.Add(empRole);
                        }
                    }
                    res = "OK";
                    return roleList;
                }
                else
                {
                    res = "员工参数错误";
                    return roleList;
                }
            }

            public string DeleteEmpRole(List<RequestClass.deleteEmpRole> deleteEmpRoles)
            {
                string res = "OK";
                string sSql = "delete from POMS.sys_role_emp where EMP_ID=:emp and ROLE_ID=:role";
                var paras = new Dictionary<string, Object>();
                try
                {
                    for (int i = 0; i < deleteEmpRoles.Count; i++)
                    {
                        paras.Clear();
                        paras.Add("emp", deleteEmpRoles[i].emp_id);
                        paras.Add("role", deleteEmpRoles[i].role_id);
                        DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras);
                    }
                    return res;
                }
                catch (Exception ex)
                {
                    res = ex.Message;
                    return res;
                }
            }

            public List<RequestClass.EmpRole> GetEmpNoRole(out string res, string empno = "", string empname = "")
            {
                List<RequestClass.EmpRole> roleList = new List<RequestClass.EmpRole>();

                //两个参数必须有且仅有一个为空
                if ((!string.IsNullOrEmpty(empno) && !string.IsNullOrEmpty(empname)) || (string.IsNullOrEmpty(empno) && string.IsNullOrEmpty(empname)))
                {
                    res = "参数必须有且仅有一个为空";
                    return roleList;
                }

                if (!string.IsNullOrEmpty(empno))
                {
                    string sSql = "select 1 from POMS.SYS_EMP where EMP_NO=:empno";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("empno", empno);
                    DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count == 0)
                    {
                        res = "此员工不存在";
                        return roleList;
                    }


                    sSql = "select a.ROLE_ID,a.ROLE_NAME from (select distinct role_id,role_name from POMS.SYS_ROLE where enabled='Y') A,(select b.ROLE_ID from poms.sys_emp a,POMS.sys_role_emp b where a.emp_id=b.emp_id(+) and a.emp_no=:empno) b WHERE A.ROLE_ID=B.ROLE_ID(+)  AND B.ROLE_ID is null";
                    dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            RequestClass.EmpRole empRole = new RequestClass.EmpRole();
                            empRole.role_id = int.Parse(dt.Rows[i][0].ToString());
                            empRole.role_name = dt.Rows[i][1].ToString();
                            roleList.Add(empRole);
                        }
                    }
                    res = "OK";
                    return roleList;
                }
                else if (!string.IsNullOrEmpty(empname))
                {
                    string sSql = "select 1 from POMS.SYS_EMP where EMP_NAME=:empname";
                    var paras = new Dictionary<string, Object>();
                    paras.Add("empname", empname);
                    DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count == 0)
                    {
                        res = "此员工不存在";
                        return roleList;
                    }


                    sSql = "select a.ROLE_ID,a.ROLE_NAME from (select distinct role_id,role_name from POMS.SYS_ROLE where enabled='Y') A,(select ROLE_ID from poms.sys_emp a,POMS.sys_role_emp b where a.emp_id=b.emp_id(+) and a.emp_nname=:empname) b WHERE A.ROLE_ID=B.ROLE_ID(+)  AND B.ROLE_ID is null";
                    paras.Clear();
                    paras.Add("empname", empname);
                    dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            RequestClass.EmpRole empRole = new RequestClass.EmpRole();
                            empRole.role_id = int.Parse(dt.Rows[i][0].ToString());
                            empRole.role_name = dt.Rows[i][1].ToString();
                            roleList.Add(empRole);
                        }
                    }
                    res = "OK";
                    return roleList;
                }
                else
                {
                    res = "员工参数错误";
                    return roleList;
                }
            }

            public string AddEmpRole(int roleid,int updateempid, string empno = "", string empname = "")
            {
                string res = "OK";
                int empid = 0;
                //两个参数必须有且仅有一个为空
                if ((!string.IsNullOrEmpty(empno) && !string.IsNullOrEmpty(empname)) || (string.IsNullOrEmpty(empno) && string.IsNullOrEmpty(empname)))
                {
                    res = "参数必须有且仅有一个为空";
                    return res;
                }
                try
                {
                    if (!string.IsNullOrEmpty(empno))
                    {
                        string sSql = "select emp_id from POMS.SYS_EMP where EMP_NO=:empno";
                        var paras = new Dictionary<string, Object>();
                        paras.Add("empno", empno);
                        DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                        if (dt.Rows.Count == 0)
                        {
                            res = "此员工不存在";
                            return res;
                        }
                        else
                        {
                            empid = int.Parse(dt.Rows[0][0].ToString());
                        }
                    }
                    else if (!string.IsNullOrEmpty(empname))
                    {
                        string sSql = "select emp_id from POMS.SYS_EMP where EMP_NAME=:empname";
                        var paras = new Dictionary<string, Object>();
                        paras.Add("empname", empname);
                        DataTable dt = DBhelper.mesdbhelper.ExecuteSQLList(sSql, paras).Tables[0];
                        if (dt.Rows.Count == 0)
                        {
                            res = "此员工不存在";
                            return res;
                        }
                        else if (dt.Rows.Count > 1)
                        {
                            res = "有重名员工，请切换工号查询";
                            return res;
                        }
                        else
                        {
                            empid = int.Parse(dt.Rows[0][0].ToString());
                        }

                    }
                    else
                    {
                        res = "员工参数错误";
                        return res;
                    }
                    string sql = "insert into POMS.sys_role_emp (ROLE_ID,EMP_ID,UPDATE_EMPID,UPDATE_TIME)values(:roleid,:empid,:updateempid,sysdate)";
                    var par = new Dictionary<string, Object>();
                    par.Clear();
                    par.Add("roleid", roleid);
                    par.Add("empid", empid);
                    par.Add("updateempid", updateempid);
                    DBhelper.mesdbhelper.ExecuteSQLList(sql, par);
                    res = "OK";
                    return res;
                }
                catch (Exception ex)
                {
                    return ex.Message;
                }
                
            }
        }
    }
}
