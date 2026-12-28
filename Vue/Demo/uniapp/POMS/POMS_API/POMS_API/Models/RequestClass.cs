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
            //public int empid { set;get; }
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
            public long up_task_id { set; get; }
            public string frequency_type { set; get; }
            public int frequency { set; get; }
            public string execute_type { set; get; }
            public string execute { set; get; }
            public int exclude_duringtime { set; get; }
        }
        #endregion

        #region 群组所属成员
        public class GroupEmp
        {
            public int group_id { set; get; }
            public int emp_id { set; get; }
            public string emp_name { set; get; }
        }
        #endregion

        #region 员工进行中的任务
        public class GoingTask
        {
            public long derive_task_id { set; get; }
            public string title { set; get; }
            public string content { set; get; }
            public string end_time { set; get; }
            public string emp_name { set; get; }
            public int importance { set; get; }
            public double interval { set; get; }
            public string status { set; get; }
        }
        #endregion

        #region 修改任务
        public class TerminateTask
        {
            public long task_id { set; get; }
            public string title { set; get; }
            public string content { set; get; }
            public string create_time { set; get; }
            public string status { set; get; }
            public string frequencyType{set;get;}
        }
        #endregion

        #region 追溯派生任务详情
        public class TraceDevireTask
        {
            //public long derive_task_id { set; get; }
            public string title { set; get; }
            public string content { set; get; }
            public List<string> imgPath { get; set; } = new List<string>();
            public string feedback { set; get; }
            public string end_time { set; get; }
            public string complete_time { set; get; }
            public long down_task_id { set; get; }
            public int review { set; get; }
        }
        #endregion

        #region 追溯派生任务明细
        public class TraceDevireTaskDetails
        {
            public long derive_task_id { set; get; }
            public string emp_name { set; get; }
            public string end_time { set; get; }
            public string status { set; get; }
            public long down_task_id { set; get; }
            public  int review { set; get; }
        }
        #endregion

        #region 追溯主任务
        public class TraceMainTask
        {
            public long task_id { set; get; }
            public string title { set; get; }
            public string content { set; get; }
            public string create_time { set; get; }
            public string status { set; get; }
        }
        #endregion

        #region 我的任务
        public class MyTask
        {
            public int mm { set; get; }
            public int ww { set; get; }
            public int dd { set; get; }
            public string status { set; get; }
            public int review { set; get; }
        }
        #endregion

        #region 我的发布
        public class MyPublish
        {
            public int mm { set; get; }
            public int ww { set; get; }
            public int dd { set; get; }
            public string status { set; get; }
            public int importance { set; get; }
        }
        #endregion

        #region 员工信息卡
        public class UserCard
        {
            public string emp_no { set; get; }
            public string emp_name { set; get; }
            public string depart_name { set; get; }
            public string email { set; get; }
            public string avatar { set; get; }
        }
        #endregion
    }
}
