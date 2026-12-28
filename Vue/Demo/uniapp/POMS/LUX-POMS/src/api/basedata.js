import http from '../utils/http'
import {uploadFile} from '../utils/http'

//通过线别ID获取线别详情
export function GetLineDetailsById(param)
{
    return http({
    url: '/api/BasicData/GetLineDetailsById',
    method: 'GET',
    data: param
  });
}

//新增线别
export function AddLine(param)
{
    return http({
    url: '/api/BasicData/AddLine',
    method: 'POST',
    data: param
  });
}

//获取班别用于线别设置
export function GetShiftOverview()
{
    return http({
    url: '/api/BasicData/GetShiftOverview',
    method: 'GET'
  });
}

//修改线别
export function ModifyLine(param)
{
    return http({
    url: '/api/BasicData/ModifyLine',
    method: 'PUT',
    data: param
  });
}

//删除线别
export function DeleteLine(param)
{
    return http({
    url: '/api/BasicData/DeleteLine?lineid='+param,
    method: 'DELETE',
    data: ""
  });
}

//获取所有线别
export function GetLineAll(param)
{
    let apiurl = '/api/BasicData/GetLineAll'
    if(param.linename != undefined)
    {
      apiurl = apiurl + '?lineName=' + param.linename
      if(param.enabled != undefined)
      {
        apiurl = apiurl + '&lineEnabled=' + param.enabled
      }
    }
    else
    {
       if(param.enabled != undefined)
       {
        apiurl = apiurl + '?lineEnabled=' + param.enabled
       }
    }

    return http({
    url: apiurl,
    method: 'GET',
    data: ""
  });
}

//获取所有部门
export function GetDepartAll(param)
{
    return http({
    url: '/api/BasicData/GetDepartAll?enabled='+param,
    method: 'GET'
  });
}

//修改部门资料
export function ModifyDepartById(param)
{
    return http({
    url: '/api/BasicData/ModifyDepartById',
    method: 'PUT',
    data:param
  });
}


//新增部门资料
export function AddDepart(param)
{
    return http({
    url: '/api/BasicData/AddDepart',
    method: 'POST',
    data:param
  });
}


//删除部门资料
export function DateleDepart(param)
{
    return http({
    url: '/api/BasicData/DateleDepart?departid='+param,
    method: 'DELETE'
  });
}


//获取操作菜单
export function GetMenu(param)
{
    return http({
    url: '/api/Base/GetMenu?empid=' + param,
    method: 'GET'
  });
}

//获取操作菜单权限
export function GetMenuAuthority(userid,funPage)
{
    return http({
    url: '/api/Base/GetMenuAuthority?empid=' + userid +'&funPage=' + funPage,
    method: 'GET'
  });
}



//获取操作菜单
export function GetUsersAll(condition,conditionData)
{
    return http({
    url: "/api/BasicData/GetUsersAll?"+ condition +'='+conditionData,
    method: 'GET'
  });
}


//获取员工资粮
export function DeleteUser(userid)
{
    return http({
    url: "/api/BasicData/DeleteUser?userid="+ userid,
    method: 'DELETE'
  });
}


//查询单个员工详情
export function GetUserById(empid)
{
    return http({
    url: "/api/BasicData/GetUserById?empid="+ empid,
    method: 'GET'
  });
}



//修改员工资料
export function UpdateEmp(param)
{
    return http({
    url: "/api/BasicData/UpdateEmp",
    method: 'PUT',
    data:param
  });
}

//新增员工资料
export function AddUser(param)
{
    return http({
    url: "/api/BasicData/AddUser",
    method: 'POST',
    data:param
  });
}


//删除角色
export function DeteleRole(roleid)
{
    return http({
    url: "/api/BasicData/DeteleRole?roleid="+roleid,
    method: 'DELETE'
  });
}



//获取所有角色权限
export function GetRoleAll(empid)
{
    return http({
    url: "/api/BasicData/GetRoleAll",
    method: 'GET'
  });
}


//获取角色权限模块
export function GetRoleProgram(roleid)
{
    return http({
    url: "/api/BasicData/GetRoleProgram?roleid="+roleid,
    method: 'GET'
  });
}

//获取角色未赋予的权限模块
export function GetRoleNullProgram(roleid)
{
    return http({
    url: "/api/BasicData/GetRoleNullProgram?roleid="+roleid,
    method: 'GET'
  });
}




//新增角色
export function AddRole(param)
{
    return http({
    url: "/api/BasicData/AddRole",
    method: 'POST',
    data:param
  });
}

//修改角色
export function UpdateRole(param)
{
    return http({
    url: "/api/BasicData/UpdateRole",
    method: 'PUT',
    data:param
  });
}



//修改角色
export function GetEmpRole(condition,conditionData)
{
    return http({
    url: "/api/BasicData/GetEmpRole?"+ condition +'='+conditionData,
      method: 'GET'
    });
}

//模块权限
export function transAuthorityLevel(level)
{
  if(level<=0) return "最低权限";
  if(level===1) return "只读";
  if(level===2) return "允许修改";
  if(level===3) return "允许删除";
  if(level===4) return "完全控制";
  if(level>=5) return "最高权限";
}

export function transTaskStatus(status)
{
  switch(status)
  {
    case 'Create':
      return '创建'
      break
    case 'Ongoing':
      return '进行'
      break
    case 'Complete':
      return '完成'
      break
    case 'Suapend':
      return '暂停'
      break
    case 'End':
      return '终止'
      break
    case 'Refuse':
      return '拒绝'
      break
    default:
        return '其它'
  }
}


//删除员工的角色
export function DeleteEmpRole(param)
{
  return http({
      url: "/api/BasicData/DeleteEmpRole",
        method: 'DELETE',
        data:param
  });
}


//获取员工没有的角色
export function GetEmpNoRole(condition,conditionData)
{
  return http({
      url: "/api/BasicData/GetEmpNoRole?"+ condition +'='+conditionData,
        method: 'GET'
  });
}





//新增员工角色
export function AddEmpRole(param)
{
    return http({
    url: "/api/BasicData/AddEmpRole?roleid="+ param.roleid +"&updateempid="+ param.updateempid +"&" + param.condition+"=" + param.conditionData,
    method: 'POST'
  });
}






//复制员工角色
export function CopyEmpRole(param)
{
    return http({
    url: "/api/BasicData/CopyEmpRole?empid="+ param.empid +"&referempno="+ param.referempno +"&updateempid=" + param.updateempid,
    method: 'POST'
  });
}




//获取所有任务标签
export function GetTag()
{
    return http({
    url: "/api/BasicData/GetTag",
    method: 'GET'
  });
}



//发布任务
export function PublishTask(param)
{
    return http({
    url: "/api/BasicData/PublishTask",
    method: 'POST',
    data:param
  });
}


//获取可用的排除时间段
export function GetDuringTime()
{
    return http({
    url: "/api/BasicData/GetDuringTime",
    method: 'GET'
  });
}

//获取群组信息
export function GetGroups(empid)
{
    return http({
    url: "/api/BasicData/GetGroups?emp_id="+empid,
    method: 'GET'
  });
}


//通过名称获取群组信息
export function GetGroupByName(param)
{
    return http({
    url: "/api/BasicData/GetGroupByName?" + param.condition+"=" + param.conditionData +"&emp_id="+ param.emp_id +"&funPage="+param.funPage,
    method: 'GET'
  });
}


//通过ID获取群组成员
export function GetGroupById(group_id)
{
    return http({
    url: "/api/BasicData/GetGroupById?group_id=" + group_id,
    method: 'GET'
  });
}



//增加群组成员
export function AddGroupEmp(groupid,empid)
{
    return http({
    url: "/api/BasicData/AddGroupEmp?groupid=" + groupid + "&empid=" + empid,
    method: 'POST'
  });
}

//删除群组成员
export function DeleteGroupEmp(groupid,empid)
{
    return http({
    url: "/api/BasicData/DeleteGroupEmp?groupid=" + groupid + "&empid=" + empid,
    method: 'DELETE'
  });
}


//新建群组
export function AddGroup(group_name,emp_id)
{
    return http({
    url: "/api/BasicData/AddGroup?group_name=" + group_name + "&emp_id=" + emp_id,
    method: 'POST'
  });
}




//检查群组是否已用于任务
export function CheckGroupUsed(group_id)
{
    return http({
    url: "/api/BasicData/CheckGroupUsed?group_id=" + group_id,
    method: 'GET'
  });
}



//生成派生任务并获取员工进行中的任务
export function GetCurTaskByEmp(empid)
{
    return http({
    url: "/api/BasicData/GetCurTaskByEmp?empid=" + empid,
    method: 'GET'
  });
}


//上传任务完成的图片
export function uploadTaskImgServer(param)
{
    return uploadFile(param);
}



//无图片完成任务
export function CompleteDeriveTaskNoImg(derive_task_id,feedback)
{
    return http({
      url: "/api/BasicData/CompleteDeriveTaskNoImg?derive_task_id=" + derive_task_id + "&feedback="+ feedback,
      method: 'POST'
    });
}



//拒绝任务
export function RefuseTask(taskid,feedback)
{
    return http({
      url: "/api/BasicData/RefuseTask?taskid=" + taskid + "&feedback="+ feedback,
      method: 'PUT'
    });
}

//新增公告
export function AddNotice(noticeText,empid)
{
    return http({
      url: "/api/BasicData/AddNotice?noticeText=" + noticeText + "&empid="+ empid,
      method: 'POST'
    });
}

//删除公告
export function DeleteNotice(noticeid, empid, funPage)
{
    return http({
      url: "/api/BasicData/DeleteNotice?noticeid=" + noticeid + "&empid="+ empid + "&funPage=" + funPage,
      method: 'DELETE'
    });
}



//修改公告
export function UpdateNotice(noticeText,noticeid,empid)
{
    return http({
      url: "/api/BasicData/UpdateNotice?noticeText=" + noticeText + "&noticeid="+ noticeid + "&empid=" + empid,
      method: 'PUT'
    });
}




//获取所有公告
export function GetNotice()
{
    return http({
      url: "/api/BasicData/GetNotice",
      method: 'GET'
    });
}

//获取员工所属公告
export function GetNoticeByEmp(empid, funPage)
{
    return http({
      url: "/api/BasicData/GetNoticeByEmp?empid=" + empid +"&funPage=" + funPage,
      method: 'GET'
    });
}



//获取员工所属公告
export function GetNoticeById(noticeid)
{
    return http({
      url: "/api/BasicData/GetNoticeById?noticeid=" + noticeid,
      method: 'GET'
    });
}




//获取员工发布的任务
export function GetTerminateTask(empid)
{
    return http({
      url: "/api/BasicData/GetTerminateTask?empid=" + empid,
      method: 'GET'
    });
}


//暂停任务
export function SuapendTask(taskid,empid)
{
    return http({
      url: "/api/BasicData/SuapendTask?taskid=" + taskid + "&empid=" + empid,
      method: 'PUT'
    });
}


//启用任务
export function EnableTask(taskid,empid)
{
    return http({
      url: "/api/BasicData/EnableTask?taskid=" + taskid + "&empid=" + empid,
      method: 'PUT'
    });
}


//删除任务
export function EndTask(taskid,empid)
{
    return http({
      url: "/api/BasicData/EndTask?taskid=" + taskid + "&empid=" + empid,
      method: 'PUT'
    });
}



//获取员工所有发布的任务
export function GetTraceMainTask(empid,time)
{
  let url =""
  if(time.length===0)
  {
    url ="/api/BasicData/GetTraceMainTask?empid="+empid
  }
  else
  {
    url ="/api/BasicData/GetTraceMainTask?empid="+empid+"&startTime=" + time[0] + "&endTime=" + time[1]
  }
    return http({
      url: url,
      method: 'GET'
    });
}





//通过任务ID获取单个主任务详情
export function GetMainTaskById(taskid)
{
    return http({
      url: "/api/BasicData/GetMainTaskById?taskid=" + taskid,
      method: 'GET'
    });
}




//获取派生任务详细并审核
export function GetDevireTaskById(taskid)
{
    return http({
      url: "/api/BasicData/GetDevireTaskById?taskid=" + taskid,
      method: 'GET'
    });
}



//获取通过主任务获取派生任务列表
export function GetDeriveTaskByTask(taskid,startTime,endTime)
{
  let url =""
  if(startTime===null || endTime===null)
  {
    url = "/api/BasicData/GetDeriveTaskByTask?taskid=" + taskid
  }
  else
  {
    url ="/api/BasicData/GetDeriveTaskByTask?taskid=" + taskid + "&startTime="+startTime+"&endTime="+endTime
  }
    return http({
      url: url,
      method: 'GET'
    });
}




//审核任务
export function ReviewDeriveTask(taskid,review)
{
    return http({
      url: "/api/BasicData/ReviewDeriveTask?taskid=" + taskid + "&review=" + review,
      method: 'PUT'
    });
}





//获取我的任务数量统计
export function GetMyTask(empid,timeRange)
{
    return http({
      url: "/api/BasicData/GetMyTask?empid="+empid+"&timeRange=" + timeRange,
      method: 'GET'
    });
}



//获取我的发布数量统计
export function GetMyPublish(empid,timeRange)
{
    return http({
      url: "/api/BasicData/GetMyPublish?empid="+empid+"&timeRange=" + timeRange,
      method: 'GET'
    });
}


//获取员工信息卡
export function GetUserCard(empid)
{
    return http({
      url: "/api/BasicData/GetUserCard?empid=" + empid,
      method: 'GET'
    });
}