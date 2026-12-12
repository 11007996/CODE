namespace POMS_API.Models
{
    public class RequestClass
    {
        #region 用于控制器BasicDataController的角色增加与修改，新增角色
        public class Role_C
        {
            public string code { set; get; }   //program_code
            public string name { set; get; }   //program_name
            public int level { set; get; }   //权限等级
            public bool useed { set; get; }  //是否开通权限
        }
        public class Role_C_List
        {
            public int roleid { set; get; }
            public string rolename { set; get; }
            public int updateemp { set; get; }
            public List<Role_C> addroles { set; get; }
        }
        #endregion

        #region 用于通过员工ID获取获取角色权限
        public class EmpRole
        {
            public int emp_id { set; get; }
            public int role_id { set; get; }
            public string role_name { set; get; }
        }
        #endregion

        #region 删除员工角色
        public class deleteEmpRole
        {
            public int emp_id { set; get; }
            public int role_id { set; get; }
        }
        #endregion
        #region 修改密码
        public class ChangePwd
        {
            public int empid { set;get; }
            public string empno { set; get; }
            public string oldPwd { set; get; }
            public string newPwd_a { set; get; }
            public string newPwd_b { set; get; }
        }
        #endregion

        #region 发布任务
        public class PublicTask
        {
            public string title { set; get; }
            public int[] tags { set; get; }
            public string content { set; get; }
            public int create_emp { set; get; }
            public string start_time { set; get; }
            public string end_time { set; get; }
            public int importance { set; get; }
            public int up_task_id { set; get; }
            public string frequency_type { set; get; }
            public int frequency { set; get; }
            public string execute_type { set; get; }
            public string execute { set; get; }
        }
        #endregion
    }
}
