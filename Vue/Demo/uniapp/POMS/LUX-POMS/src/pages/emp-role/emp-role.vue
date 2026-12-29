<template>
    <view class="emp-role">
        <view class="query-tab">
            <view class="querycondition"><uni-data-select  v-model="condition" :localdata="queryitem" hideRight="true" mode="none"></uni-data-select></view>
            <input class="queryinput" focus v-model="conditionData" @blur="onGetRole(condition,conditionData)"/>
            <view class="query-btn" @click="onGetRole(condition,conditionData)">
                <uni-icons type="search" color="white" size="30"></uni-icons>
            </view>
        </view>

		<uni-grid class="emp-role-grid" :column="4" :highlight="false"  :showBorder=false>
			<uni-grid-item v-for="(item, index) in dataList" :index="index" :key="item.roleid" @click="onNavigator(item.role_id)">
                 <uni-icons v-if="!isDelete" class="grid-item-badge"  type="closeempty" size="20" color="white" @click.stop="onDeleteRole(item.role_id,item.emp_id)"></uni-icons>
                <view class="grid-item-box">
				    <uni-icons type="auth" :size="30" color="#777"/>
				    <view class="text">{{item.role_name}}</view>
				</view>
			</uni-grid-item>
            <uni-grid-item>
				<view class="grid-item-box" @click="onAddRole(condition,conditionData)">
					<uni-icons type="plusempty" :size="30" color="#777" />
				</view>
                <uni-drawer class="drawer" ref="showLeft" mode="left" :width="180">
                    <scroll-view class="scroll-view-box" scroll-y="true">
		        			<view class="info-content" v-for="item in drawerList" :key="item.role_id">
		        				<text>{{item.role_name}}</text>
                                <uni-icons type="plus" :size="25" color="#366bb3"  @click="onAddRoleToEmp(item.role_name,item.role_id,condition,conditionData)"/>
		        			</view>
		        	</scroll-view>
                </uni-drawer>
			</uni-grid-item>
            <uni-grid-item>
				<view class="grid-item-box" @click="onCopyRole">
					<uni-icons type="personadd" :size="30" color="#777" />
				</view>
			</uni-grid-item>
		</uni-grid>

        <view class="btn">
            <view v-if="isDelete" class="btn-Delete" @click="showDelete">删&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;除</view>
            <view v-else class="btn-center">
                <view  class="btn-cancel" @click="showCancel">取&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;消</view>
                <view  :class="OKClass" @click="onDeleteOK">完&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;成</view>
            </view>
        </view>
        
    </view>
</template>

<script setup>
    import {ref,reactive, computed} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {GetEmpRole,DeleteEmpRole,GetEmpNoRole,AddEmpRole,GetUsersAll,CopyEmpRole} from '../../api/basedata'
    
    const showLeft= ref(null);
    const drawerList = ref([])

    let modifyEmp = [];

    // const OKClass = ref("btn-OK-1")

    const queryitem = reactive([
        {"value": "empno","text": "工号","disable": false},
        {"value": "empname","text": "姓名","disable": false}
    ]);
    const condition = ref("empno")
    const conditionData = ref("")

    const dataList = ref([])
    const modiftDataList = ref([])

    const isDelete = ref(true)

    onLoad(async ()=>{
        await CheckToken()
    })

    const OKClass = computed(()=>{
        if(modiftDataList.value.length>0)
        {
            return "btn-OK-2";
        }
        else
        {
            return "btn-OK-1";
        }
    })

    function showDelete()
    {
        if(dataList.value.length===0) return;
        isDelete.value = !isDelete.value
    }
    function showCancel()
    {
        modiftDataList.value.length=0;
        onGetRole(condition.value,conditionData.value)
        isDelete.value = !isDelete.value
    }

    function onNavigator(roleid)
    {
        if(!isDelete.value) return;
        uni.navigateTo({
            url:'../../pages/emp-role-details/emp-role-details',
            success: (res) => {
    			res.eventChannel.emit('sendData', { roleid:  roleid})
  			}
        })
    }

    async function onGetRole(condition,conditionData)
    {
        if(conditionData.value=="")
        {
            uni.showToast({
                title:"参数不能为空",
                icon:'error',
                duration:1000
            })
            return;
        }
        const res = await GetEmpRole(condition,conditionData)
        if(res.data.status===0)
        {
            if(res.data.data.length===0)
            {
                dataList.value.length=0;
                const uRes = await GetUsersAll(condition,conditionData)
                if(uRes.data.status===0){
                    modifyEmp.length=0
                    modifyEmp = uRes.data.data[0]
                }
            }
            else
            {
                dataList.value.length=0;
                dataList.value = res.data.data[0]
                modifyEmp[0] = res.data.data[0][0]
            }
            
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
    function onDeleteRole(roleid,empid)
    {
        let idx =dataList.value.findIndex(x=>x.role_id==roleid)
        modiftDataList.value.push({emp_id:empid,role_id:roleid})
        dataList.value.splice(idx,1)
    }

    async function onDeleteOK()
    {
        if(modiftDataList.value.length===0) return;
        
        const res = await DeleteEmpRole(modiftDataList.value);
        if(res.data.status===0)
        {
            isDelete.value = !isDelete.value
            modiftDataList.value.length=0;
        }
        else
        {
            modiftDataList.value.length=0;
            uni.showModal({
                title:"提示",
                content:res.data.msg,
                showCancel:false
            })
        }
    }

    async function onAddRole(condition,conditionData)
    {
        if(conditionData.value=="")
        {
            uni.showToast({
                title:"员工信息不能为空",
                icon:'error',
                duration:1000
            })
        }
        const res = await GetEmpNoRole(condition,conditionData)
        if(res.data.status===0)
        {
            drawerList.value = res.data.data[0]
            showLeft.value.open();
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
    async function onAddRoleToEmp(rolename,roleid,condition,conditionData)
    {
        const res = await AddEmpRole({roleid:roleid,updateempid:uni.getStorageSync('userId'),condition:condition,conditionData:conditionData});
        if(res.data.status===0)
        {
            showLeft.value.close();
            dataList.value.push({emp_id:modifyEmp[0].emp_id,role_id:roleid,role_name:rolename})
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

    function onCopyRole()
    {
        uni.showModal({
            title:"角色复制",
            editable:true,
            placeholderText:"输入参考人工号",
            success:async function(res){
                if(res.confirm)
                {
                    if(modifyEmp.length===0)
                    {
                        uni.showToast({
                            title:"员工参数不能为空",
                            icon:'error',
                            duration:1000
                        })
                        return;
                    }
                    const Empres = await CopyEmpRole({empid:modifyEmp[0].emp_id,referempno:res.content,updateempid:uni.getStorageSync('userId')})
                    if(Empres.data.status===0)
                    {
                        onGetRole(condition.value,conditionData.value)
                    }
                    else
                    {
                        uni.showModal({
                            title:"提示",
                            content:Empres.data.msg,
                            showCancel:false
                        })
                    }
                }
            }
        })
    }
    
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .emp-role{
        margin:25rpx;
        .query-tab{
            border:1px solid $lux-primary-l;
            border-radius: 10rpx;
            // overflow: hidden;
            display: flex;
            align-items: center;
            // justify-content: space-between;
            width: 700rpx;
            height:60rpx;
			position: relative;
            .querycondition{
                border:none;
				width: 100rpx;
				height: 60rpx;
				display: flex;
				align-items: center;
				justify-content: center;
            }
            .queryinput{
                height:100%;
				flex:1;
            }
            .query-btn{
                background:$lux-primary-l;
                height:60rpx;
                width:100rpx;
                display: flex;
                align-items: center;
                justify-content: center;
                color:$background-black-1;
                border-radius:0rpx 10rpx 10rpx 0rpx;
				position: absolute;
				right: 0rpx;
            }
        }
        .emp-role-grid{
            margin-top: 20rpx;
            .grid-item-badge{
                position: absolute;
                right:10rpx;
                top: 10rpx;
                background-color: $background-red-2;
                border-radius: 50%;
                padding: 3rpx;

            }
            .grid-item-box{
                margin:5rpx;
                flex: 1;
                display: flex;
		        flex-direction: column;
		        align-items: center;
		        justify-content: center;
                background-color:$background-black-1;
                border-radius: 20rpx;
            }
            .drawer{
                .scroll-view-box{
                    margin-top: 100rpx;
                    margin-bottom: 100rpx;
                    height:calc(100vh - 200rpx);
                    .info-content{
                        height:80rpx;
                        padding-left:20rpx;
                        padding-right:30rpx;
                        background-color: $background-black-1;
                        border-bottom: 2px solid white;
                        display:flex;
                        align-items: center;
                        justify-content: space-between;
                    }
                }
            }
            
        }

        .btn{
            width: 100%;
            color:white;
            margin-top: 100rpx;
            .btn-Delete{
                width: 100%;
                height: 80rpx;
                background-color: $background-red-2;
                display: flex;
                align-items: center;
                justify-content: center;
                border-radius: 15rpx;
            }
            .btn-center{
                display: flex;
                align-items: center;
                justify-content: center;
                .btn-cancel{
                    height: 80rpx;
                    width: 48%;
                    background-color: $lux-primary;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    border-radius: 15rpx;
                    margin-right: 10rpx;
                }
                .btn-OK-1{
                    height: 80rpx;
                    width: 48%;
                    background-color: #CCC;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    border-radius: 15rpx;
                }
                .btn-OK-2{
                    height: 80rpx;
                    width: 48%;
                    background-color: $background-red-2;
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    border-radius: 15rpx;
                }
            }
            
        }
    }
</style>