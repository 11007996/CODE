<template>
    <custom-nav-bar class="nav-bar" :title=titlename :iconsize="23"  @onNavigator="onCancel"></custom-nav-bar>
    <view class="user-details">
        <uni-forms class="userFrom" ref="userFrom" :modelValue="userData" :rules="rules">
            <uni-forms-item name="emp_no" required label="工号">
                <uni-easyinput
                  class="inputControl"
                  v-model="userData.emp_no"
                  placeholder=""
                  :disabled=onlyRead
                ></uni-easyinput>
            </uni-forms-item>
            <uni-forms-item name="emp_name" required label="姓名">
                <uni-easyinput
                  class="inputControl"
                  type="text"
                  v-model="userData.emp_name"
                  placeholder=""
                  :disabled=onlyRead
                ></uni-easyinput>
            </uni-forms-item>
            <uni-forms-item name="email" label="邮箱">
                <uni-easyinput
                  class="inputControl"
                  type="text"
                  v-model="userData.email"
                  placeholder=""
                  :disabled=onlyRead
                ></uni-easyinput>
            </uni-forms-item>
            <uni-forms-item name="depart_id" label="部门">
			    <uni-data-select class="inputControl" v-model="userData.depart_id" :localdata="departData" :disabled=onlyRead ></uni-data-select>
            </uni-forms-item>
            <uni-forms-item name="supervisor" label="主管">
                <uni-easyinput
                  class="inputControl"
                  type="text"
                  v-model="userData.supervisor"
                  placeholder=""
                  :disabled=onlyRead
                ></uni-easyinput>
            </uni-forms-item>
            <uni-forms-item name="line_id" label="线别">
			    <uni-data-select class="inputControl" v-model="userData.line_id" :localdata="lineData" :disabled=onlyRead></uni-data-select>
            </uni-forms-item>
            <uni-forms-item name="shift" label="班别">
			    <uni-data-select class="inputControl" v-model="userData.shift_id" :localdata="shiftData" :disabled=onlyRead></uni-data-select>
            </uni-forms-item>
            <uni-forms-item name="enabled" required label="启用">
                <uni-data-select class="inputControl" v-model="userData.enabled" :localdata="enabledData" :disabled=onlyRead></uni-data-select>
            </uni-forms-item>
            <uni-forms-item name="remark" label="备注">
                <uni-easyinput
                  class="inputControl"
                  type="text"
                  v-model="userData.remark"
                  placeholder=""
                  :disabled=onlyRead
                ></uni-easyinput>
                
            </uni-forms-item>
            <view  v-if="!onlyRead" class="resetpwd" @click="onResetPwd()"><text>重置密码</text></view>
            <uni-forms-item class="btn">
                <button v-if="!onlyRead" class="userBtn" type="primary" :loading="loading" @click="onConfirm">确定</button>
                <button v-if="!onlyRead" class="userBtn" @click="onCancel">取消</button>
            </uni-forms-item>
        </uni-forms>
    </view>
</template>

<script setup>
    import {ref,reactive,getCurrentInstance} from 'vue'
    import { onLoad } from '@dcloudio/uni-app';
    import {CheckToken,ResetPwd} from '../../api/base'
    import {GetUserById,GetDepartAll,GetLineAll,GetShiftOverview,AddUser,UpdateEmp} from '../../api/basedata'
    const titlename = ref("");
    const onlyRead = ref(false)
    const empid = ref(0)
    const openTyle = ref(null)
    const userFrom = ref(null)
    const userData = ref({
        emp_id:0,
        emp_no:"",
        emp_name:"",
        update_userid:"",
        enabled:"Y",
        shift_id:0,
        depart_id:0,
        email:"",
        remark:"",
        line_id:0,
        supervisor:""
    })
    const shiftData = ref([])
    const departData = ref([])
    const lineData = ref([])
    const enabledData = reactive([{"value": "Y","text": "Y","disable": false},{"value": "N","text": "N","disable": false}])
    const rules = reactive({
      email:{
        rules: [
        //   { required: true, errorMessage: '线体不能为空' },
          {format: 'email',errorMessage: '邮箱地址不符'}
        ]},
        enabled: {
        rules: [
        { required: true, errorMessage: '必选' },
        // { minLength: 7,maxLength:12, errorMessage: '密码长度7-12位' }
      ]}
    })

    // const instance = getCurrentInstance()
    onLoad(async (data)=>{
      await CheckToken();
      
    //   const channel = instance.proxy.getOpenerEventChannel()
    //   channel.on('sendData', data=>{
    //     if(data.empid!==0)
    //     {
    //         empid.value = data.empid;
    //         console.log(empid.value)
    //     }
    //     openTyle.value = data.opentyle;
    //     })
        if(data.empid!==0)
        {
            empid.value = data.empid;
            console.log(empid.value)
        }
        openTyle.value = data.opentyle;
        
        const departRes =await GetDepartAll('Y')
        if(departRes.data.status===0)
        {
            for(var s of departRes.data.data[0])
            {
                departData.value.push({"value": s.departId,"text": s.departCode,"disable": false})
            }
        }
        else
        {
            departData.value=null;
        }

        const lineRes =await GetLineAll({lineName:"",lineEnabled:'Y'})
        if(lineRes.data.status===0)
        {
            for(var s of lineRes.data.data[0])
            {
                lineData.value.push({"value": s.lineId,"text": s.lineName,"disable": false})
            }
        }
        else
        {
            lineData.value=null;
        }

        const shiftRes =await GetShiftOverview()
        if(shiftRes.data.status===0)
        {
            for(var s of shiftRes.data.data[0])
            {
                shiftData.value.push({"value": s.shiftid,"text": s.shiftName,"disable": false})
            }
        }
        else
        {
            shiftData.value=null;
        }

        if(openTyle.value==='View')  //查看
        {
            titlename.value = "用户查看";
            onlyRead.value= true;
            const userRes =await GetUserById(empid.value);
            if(userRes.data.status===0)
            {
                userData.value = userRes.data.data[0];
            }
            else
            {
                userData.value=null;
            }
            
        }
        else if(openTyle.value==='Modify'){   //修改
            titlename.value = "用户修改";
            onlyRead.value= false;
            const userRes =await GetUserById(empid.value);
            if(userRes.data.status===0)
            {
                userData.value = userRes.data.data[0];
            }
            else
            {
                userData.value=null;
            }
        }
        else if(openTyle.value==='Add'){    //新增
            titlename.value = "用户新增";
            onlyRead.value= false;
            userData.value.enabled='Y';
        }
      
    })

    function onCancel()
    {
        uni.navigateBack()
    }
    async function onConfirm()
    {
        if(openTyle.value==='Add')
        {
            if (!userFrom.value) return;
            try{
                await userFrom.value.validate()
                const userRes = await AddUser({
                    emp_id:userData.value.emp_id,
                    emp_no:userData.value.emp_no,
                    emp_name:userData.value.emp_name,
                    enabled:userData.value.enabled,
                    update_empid:uni.getStorageSync('userId'),
                    shift_id:userData.value.shift_id,
                    depart_id:userData.value.depart_id,
                    depart_code:"",
                    email:userData.value.email,
                    remark:userData.value.remark,
                    line_id:userData.value.line_id,
                    supervisor:userData.value.supervisor
                })
                if(userRes.data.status===0)
                {
                    onlyRead.value = true;
                }
                else
                {
                    uni.showModal({
                        title: '错误',
	                    content: userRes.data.msg
                    })
                }
            }
            catch(err)
            {
                uni.showToast({
                    title: err,
                    icon:'none',
	                duration: 3000
                });
            }
        }
        else if(openTyle.value==='Modify')
        {
            if (!userFrom.value) return;
            await userFrom.value.validate()
            try{
                const res =await UpdateEmp({
                    emp_id:userData.value.emp_id,
                    emp_no:userData.value.emp_no,
                    emp_name:userData.value.emp_name,
                    enabled:userData.value.enabled,
                    update_empid:uni.getStorageSync('userId'),
                    shift_id:userData.value.shift_id,
                    depart_id:userData.value.depart_id,
                    depart_code:"",
                    email:userData.value.email,
                    remark:userData.value.remark,
                    line_id:userData.value.line_id,
                    supervisor:userData.value.supervisor
                })
                if(res.data.status===0)
                {
                    onlyRead.value = true;
                }
                else
                {
                    uni.showModal({
                        title: "错误",
	                    content: res.data.msg
                    })
                }
            }
            catch(err)
            {
                uni.showToast({
                    title: err,
                    icon:'none',
	                duration: 3000
                });
            }
        }
    }

    async function onResetPwd()
    {
        try{
            const res = await ResetPwd({
                empid:userData.value.emp_id,
                empno:userData.value.emp_no
            })
            if(res.data.status===0)
            {
                uni.showToast({
                    title:res.data.msg,
                    icon:'success',
                    duration:1000,
                    success:function(){
                        onlyRead.value = true
                    }
                })

            }
            else
            {
                uni.showModal({
                title:"提示",
                content:res.data.msg,
                showCancel:false
            })
            }
        }
        catch(err)
        {
            uni.showModal({
                title:"提示",
                content:err.data.title,
                showCancel:false
            })
        }
    }
</script>

<style lang="scss" scoped>
    .user-details{
		margin: 25rpx;
        .userFrom{
            margin: 25rpx;
            .btn{
                margin-top:50rpx;
                .userBtn{
                    width: 50%;
                    display:inline-flex;
                    justify-content: center;
                    align-items: center;
                }
            }
        }
        .resetpwd{
            color:red;
            Text-align:right;
            margin-top: -20rpx;
            margin-right: 25rpx;
            text-decoration: underline;
            font-size: 35rpx;
        }
    }
</style>