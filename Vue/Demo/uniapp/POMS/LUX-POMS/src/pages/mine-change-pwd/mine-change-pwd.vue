<template>
    <view class="mine-change-pwd">
        <view class="empno">
            <text>工号：</text>
            <text>{{ empno }}</text>
        </view>
        <uni-forms class="pwdFrom" ref="pwdFrom" :modelValue="pwdData" :rules="rules">
            <uni-forms-item name="oldPwd" required label="原密码">
                <uni-easyinput
                type="password"
                  class="inputControl"
                  v-model="pwdData.oldPwd"
                  placeholder="输入原密码"
                ></uni-easyinput>
            </uni-forms-item>
            <uni-forms-item name="newPwd_a" label="新密码">
                <uni-easyinput
                  type="password"
                  class="inputControl"
                  v-model="pwdData.newPwd_a"
                  placeholder="输入新密码"
                ></uni-easyinput>
            </uni-forms-item>
            <uni-forms-item name="newPwd_b" label="新密码">
                <uni-easyinput
                  type="password"
                  class="inputControl"
                  v-model="pwdData.newPwd_b"
                  placeholder="输入新密码"
                ></uni-easyinput>
            </uni-forms-item>
            <!-- <view class="resetpwd" @click="onResetPwd()"><text>重置密码</text></view> -->
            <uni-forms-item class="btn">
                <button  class="pwdBtn-center" type="primary" @click="onConfirm">确定</button>
                <button  class="pwdBtn-cancel" @click="onCancel">取消</button>
            </uni-forms-item>
        </uni-forms>
        
        <view>
            <uni-section class="mb-10" title="注意事项"  type="line" titleFontSize="30rpx"></uni-section>
            <uni-notice-bar text="1.密码最低8位 \n2.必须包含字母及数字 \n3.重置密码默认为1234abcd" />
        </view>
    </view>
</template>

<script setup>
    import {reactive, ref,getCurrentInstance} from 'vue'
    import { onLoad } from '@dcloudio/uni-app';
    import {CheckToken,ChangePassword, ResetPwd} from '../../api/base'
    const empno = ref("")
    let empid = 0;
    const pwdFrom = ref(null)
    const pwdData = reactive({
        oldPwd:"",
        newPwd_a:"",
        newPwd_b:""
    })
    const rules = reactive({
      oldPwd:{
        rules: [
          { required: true, errorMessage: '原密码不能为空' },
          { minLength: 8, errorMessage: '账号最少为8位' },
          {pattern:'^(?=.*[A-Za-z])(?=.*\\d)[A-Za-z0-9]{8,}$',errorMessage: '必须包含数字和字母'}
        ]},
        newPwd_a: {
          rules: [
          { required: true, errorMessage: '新密码不能为空' },
          { minLength: 8, errorMessage: '账号最少为8位' },
          {pattern:'^(?=.*[A-Za-z])(?=.*\\d)[A-Za-z0-9]{8,}$',errorMessage: '必须包含数字和字母'},
          {
                validateFunction(rule, value, data, callback) {
                    if (value === data.oldPwd) {
                        callback('新密码不能与原密码相同')
                    }
                    return true
                }
            }
        ]},
        newPwd_b: {
          rules: [
          { required: true, errorMessage: '新密码不能为空' },
          { minLength: 8, errorMessage: '账号最少为8位' },
          {pattern:'^(?=.*[A-Za-z])(?=.*\\d)[A-Za-z0-9]{8,}$',errorMessage: '必须包含数字和字母'},
          {
                validateFunction(rule, value, data, callback) {
                    if (value === data.oldPwd) {
                        callback('新密码不能与原密码相同')
                    }
                    return true
                }
            },
            {
                validateFunction(rule, value, data, callback) {
                    if (value !== data.newPwd_a) {
                        callback('两次密码输入不一致')
                    }
                    return true
                }
            }
        ]}
    })
    const instance = getCurrentInstance()
    onLoad(async ()=>{
        // await CheckToken()
        const channel = instance.proxy.getOpenerEventChannel()
        channel.on('sendData', data=>{
            if(data.empid)
            {
                empid = data.lineid;
            }
            if(data.empno)
            {
                empno.value = data.empno;
            }
        })
    })

    async function onConfirm()
    {
        if (!pwdFrom.value) return;
        await pwdFrom.value.validate()
        try
        {
            const res = await ChangePassword({
                // empid:uni.getStorageSync('userId'),
                empno:empno.value,
                oldPwd:pwdData.oldPwd,
                newPwd_a:pwdData.newPwd_a,
                newPwd_b:pwdData.newPwd_b
            })
            if(res.data.status===0)
            {
                uni.showToast({
                    title:"修改成功",
                    icon:'success',
                    duration:1000
                })
                uni.reLaunch({
                    url:'../../pages/login/login'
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
            uni.showToast({
                title: err.data.title,
                icon:'none',
	            duration: 3000
            });
        }

    }

    function onCancel()
    {
        pwdData.oldPwd = "";
        pwdData.newPwd_a = "";
        pwdData.newPwd_b = "";
    }

    async function onResetPwd()
    {
        const res = await ResetPwd({
                empid:uni.getStorageSync('userId'),
                empno:uni.getStorageSync('userNo')
            })
            if(res.data.status===0)
            {
                uni.showToast({
                    title:"修改成功",
                    icon:'success',
                    duration:1000
                })
                uni.reLaunch({
                    url:'../../pages/login/login'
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
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .mine-change-pwd{
        margin:25rpx;
        .empno{
            background-color: $background-black-1;
            border-radius: 10rpx;
            margin-bottom: 25rpx;
            height:100rpx;
            display:flex;
            align-items: center;
            text{
                margin-left: 25rpx;
                color: $lux-primary;
                font-size: large;
            }
        }
        .pwdFrom{
            :deep(.inputControl){
                margin-left: -10rpx;
            }
            // position:relative;
            // .resetpwd{
            //     color:red;
            //     Text-align:right;
            //     margin-top: -40rpx;
            //     margin-right: 25rpx;
            //     text-decoration: underline;
            //     font-size: 35rpx;
            // }
        }
        
        .btn{
            margin-top: 50rpx;
            .pwdBtn-center{
                display:inline-block;
                width:48%;
                margin-right: 10rpx;

            }
            .pwdBtn-cancel{
                display:inline-block;
                width:48%;
                margin-left: 10rpx;
            }
        }
    }
</style>