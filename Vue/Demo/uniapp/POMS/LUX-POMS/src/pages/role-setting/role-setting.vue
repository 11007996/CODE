<template>
    <custom-nav-bar class="nav-bar" :title="'角色设置'" :iconsize="23"  @onNavigator="onNavigator">
        <template v-if="roleModifyData.length>0" v-slot:right>
            <uni-icons type="checkmarkempty" size="23"  @click="onModifyRoleProgram"></uni-icons>
        </template>
    </custom-nav-bar>
    <view class="role-setting">
        <!-- <uni-nav-bar v-if="roleModifyData.length>0" left-icon="left" title="角色设置" @clickRight="onModifyRoleProgram" @clickLeft="onNavigator">
            <template v-slot:right><uni-icons class="checkmarkempty-icons" type="checkmarkempty" color="#79a0d6" size="30"></uni-icons></template>
        </uni-nav-bar>
        <uni-nav-bar v-else left-icon="left" title="角色设置"  @clickLeft="onNavigator"/> -->
        
        <view v-if="roleData.length>0" class="useed">
            <view class="useed-text"><text>已开权限</text></view>
            <role-index-list v-for="(item,index) in roleData" :key="index" :title="item.title" :programs="item.programs"  @upModifyData="upModifyDataRole"/>
        </view>
        <view v-if="roleNullData.length>0" class="unuseed">
            <view class="useed-text"><text>未开权限</text></view>
            <role-index-list v-for="(item,index) in roleNullData" :key="index" :title="item.title" :programs="item.programs" @upModifyData="upModifyDataRole"/>
        </view>
    </view>

    
</template>

<script setup>
    import {ref} from 'vue'
    import { getCurrentInstance} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {GetRoleProgram,GetRoleNullProgram,AddRole,UpdateRole} from '../../api/basedata'
    const rawRoleid = ref(0)
    const rawRolename = ref("")
    const roleData = ref([])
    const roleNullData= ref([])
    const roleModifyData = ref([])
    const roleName = ref("")
    // const roleData = ref([
    //     {title:"1",programs:[
    //         {code:"1-2-3",name:"线体管理",level:2,useed:true},
    //         {code:"1-2-4",name:"线理",level:5,useed:true},
    //         {code:"1-2-5",name:"线体理",level:3,useed:true},
    //     ]}
    // ])
    const RoleProgram = ref([])
    const RoleNullProgram = ref([])
    const instance = getCurrentInstance()
    onLoad(async ()=>{
        await CheckToken()
        const channel = instance.proxy.getOpenerEventChannel()
        channel.on('sendData', data=>{
            if(data.roleid)
            {
                rawRoleid.value = data.roleid;
                rawRolename.value = data.rolename;
            }
        })
        const roleProgramRes = await GetRoleProgram(rawRoleid.value);   //所有已开通的权限模块
        if(roleProgramRes.data.status==0)
        {
            if(roleProgramRes.data.data.length>0)
            {
                const dataRole = roleProgramRes.data.data[0];
                wiashProgramData(dataRole,roleData,true)
            }
        }
        const roleNullProgramRes = await GetRoleNullProgram(rawRoleid.value);    //未开通的权限模块
        if(roleNullProgramRes.data.status==0)
        {
            if(roleNullProgramRes.data.data.length>0)
            {
                const dataRole = roleNullProgramRes.data.data[0];
                wiashProgramData(dataRole,roleNullData,false)
            }
        }
    })

    //清洗数据,更新页面
    function wiashProgramData(data,showDada,useed)
    {
        let pre_title=0;
        const len = data.length
        for(let i=0;i<len;i++)
        {
            let programtitle = data[i].program_code.split('-')[0];
            if(programtitle!==pre_title)
            {
                let program = {title:programtitle,programs:[]}
                pre_title=programtitle
                for(;i<len;i++)
                {
                    programtitle = data[i].program_code.split('-')[0];
                    if(programtitle===pre_title)
                    {
                        if(data[i].authority_level===undefined)
                        {
                            program.programs.push({code:data[i].program_code,name:data[i].fun_cn,level:undefined,useed:useed})
                            pre_title=programtitle
                        }
                        else
                        {
                            program.programs.push({code:data[i].program_code,name:data[i].fun_cn,level:data[i].authority_level,useed:useed})
                            pre_title=programtitle
                        }
                    }
                    else
                    {
                        i--;
                        break;
                    }
                }
                showDada.value.push(program)
            }
        }
    }



    //修改更新页面
    function upModifyDataRole(modifyData)
    {
        let title = modifyData.code.split("-")[0]
        let useed = modifyData.useed
        if(useed)
        {
            //增加权限减少未开通的模块数组
            let roleDataIndex = roleNullData.value.findIndex(x=>x.title==title)
            let programD = roleNullData.value[roleDataIndex].programs
            let roleDataProgramsIndex = programD.findIndex(x=>x.code==modifyData.code)
            roleNullData.value[roleDataIndex].programs.splice(roleDataProgramsIndex,1)
            if(roleNullData.value[roleDataIndex].programs.length===0)
            {
                roleNullData.value.splice(roleDataIndex,1)
            }

            //增加权限增加开通的模块数组
            if(roleData.value.findIndex(x=>x.title==title)===-1)
            {
                roleData.value.push({title:title,programs:[modifyData]})
            }
            else
            {
                roleData.value[roleData.value.findIndex(x=>x.title==title)].programs.push(modifyData);
            }

        }
        else
        {
            //减少权限减少开通的模块数组
            let roleDataIndex = roleData.value.findIndex(x=>x.title==title)
            let programD = roleData.value[roleDataIndex].programs
            let roleDataProgramsIndex = programD.findIndex(x=>x.code==modifyData.code)
            roleData.value[roleDataIndex].programs.splice(roleDataProgramsIndex,1)
            if(roleData.value[roleDataIndex].programs.length===0)
            {
                roleData.value.splice(roleDataIndex,1)
            }

            //减少权限增加未开通的模块数组
            if(roleNullData.value.findIndex(x=>x.title==title)===-1)
            {
                roleNullData.value.push({title:title,programs:[modifyData]})
            }
            else
            {
                roleNullData.value[roleNullData.value.findIndex(x=>x.title==title)].programs.push(modifyData);
            }

        }


        //汇总所有要修改的数据
        let ModifyDataIndex = roleModifyData.value.findIndex(x=>x.code==modifyData.code)
        if(ModifyDataIndex>=0)
        {
            roleModifyData.value.splice(ModifyDataIndex,1)
            roleModifyData.value.push(modifyData)
        }
        else
        {
            roleModifyData.value.push(modifyData)
        }
    }

    //提交修改
    async function onModifyRoleProgram()
    {
        if(rawRoleid.value===-99)
        {
            uni.showModal({
                title: '新建角色',
	            content: '',
                editable:true,
                placeholderText:"请输入角色名",
                success:async function(res){
                    if(res.confirm)
                    {
                        uni.showLoading({
                        	title: '操作中'
                        });
                        let roles = {roleid:rawRoleid.value,rolename:res.content,updateemp:uni.getStorageSync("userId"),addroles:roleModifyData.value}
                        const roleRes = await AddRole(roles)
                        uni.hideLoading();
                        if(roleRes.data.status===0)
                        {
                            uni.showToast({
                                title: '新增完成',
                                icon:'success',
	                            duration: 1000
                            });
                            roleModifyData.value.length=0;
                        }
                    }
                }
            })
        }
        else
        {
            uni.showLoading({
            	title: '操作中'
            });
            let roles = {roleid:rawRoleid.value,rolename:rawRolename.value,updateemp:uni.getStorageSync("userId"),addroles:roleModifyData.value}
            const roleRes = await UpdateRole(roles)
            uni.hideLoading();
            if(roleRes.data.status===0)
            {
                uni.showToast({
                    title: '修改完成',
                    icon:'success',
	                duration: 1000
                });
                roleModifyData.value.length=0;
            }
        }
    }
    function dialogInputConfirm(value)
    {
        roleName.value=value
    }


    function onNavigator()
    {
        uni.hideLoading();
        if(roleModifyData.value.length>0)
        {
            uni.showModal({
                title:"提示",
                content:"修改内容未提交，确认返回上一页？",
                success:function(res)
                {
                    if(res.confirm)
                    {
                        uni.redirectTo({
                            url:'../../pages/role/role'
                        })
                    }
                }
            })
        }
        else
        {
            uni.redirectTo({
                url:'../../pages/role/role'
            })
        }
    }

</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .role-setting{
        margin: 25rpx;
        .useed-text{
            // background-color: $background-black-3;
            margin-top: 50rpx;
            padding-left: 30rpx;
            padding-bottom: 10rpx;
            display:flex;
            align-items: center;
            font-size: larger;
            border-bottom: 5px solid $background-black-5;
        }
    }
</style>