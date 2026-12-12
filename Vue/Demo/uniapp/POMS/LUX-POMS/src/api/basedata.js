import http from '../utils/http'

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


export function transAuthorityLevel(level)
{
  if(level<=0) return "最低权限";
  if(level===1) return "只读";
  if(level===2) return "允许修改";
  if(level===3) return "允许删除";
  if(level===4) return "完全控制";
  if(level>=5) return "最高权限";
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



//获取发布任务
export function PublishTask(param)
{
    return http({
    url: "/api/BasicData/PublishTask",
    method: 'POST',
    data:param
  });
}



//获取群组信息
export function GetGroups()
{
    return http({
    url: "/api/BasicData/GetGroups",
    method: 'GET'
  });
}