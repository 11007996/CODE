<template>
    <view class="group-details-modify">
        <!-- <uni-nav-bar left-icon="left" right-icon="plus" :title=group_name @clickRight="onAddGroup" @clickLeft="onNavigator"/> -->
        <uni-nav-bar left-icon="left"  :title=group_name  @clickLeft="onNavigator"/>
        <view class="query-tab">
            <uni-data-select class="querycondition" v-model="condition" :localdata="queryitem" hideRight="true" mode="none"></uni-data-select>
            <input class="queryinput" focus v-model="conditionData" @focus="onClearQueryEmp"/>
            <view class="query-btn" @click="onGetGroupEmp(condition,conditionData)" @tap="showPopup = true">
                <uni-icons type="search" color="white" size="30"></uni-icons>
            </view>
        </view>
        <view class="query-emp" v-if="queryEmp.length>0">
            <view class="query-emp-item" v-for="(item,idx) in queryEmp" :key="item.emp_id" @click="onModifyEmp(item.emp_id,idx)">{{ item.emp_name }}&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;{{ item.depart_code }}</view>
        </view>

        <checkbox-group class="query-chb">
			<label v-for="(item,index) in empData" :key="item.emp_id" @click="checkboxChange(item.emp_id,index)">
				<checkbox  :value=item.emp_id color="#FFCC33" style="transform:scale(0.7)" checked />
                {{ item.emp_name }}
			</label>
		</checkbox-group>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import {getCurrentInstance} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {GetUsersAll,AddGroupEmp,DeleteGroupEmp} from '../../api/basedata'
    

    const queryitem = ref([
        {"value": "empno","text": "工号","disable": false},
        {"value": "empname","text": "姓名","disable": false}
    ])
    const condition = ref("empno")
    const conditionData = ref("")

    const empModifyData = ref([1])
    const queryEmp = ref([
        // {emp_id:"123456","emp_no":"qqw13454","emp_name":"张三","depart_code":"IT"},
        // {emp_id:"123456","emp_no":"qqw13454","emp_name":"张三","depart_code":"IT"}
        ])
    
    const group_name = ref("")
    const group_id = ref(0)

    const empData = ref([
        // {group_id:1,emp_id:1,emp_name:"张三"},
        // {group_id:1,emp_id:2,emp_name:"张三"},
        // {group_id:1,emp_id:3,emp_name:"张三"},
        // {group_id:1,emp_id:4,emp_name:"张三"},
        // {group_id:1,emp_id:5,emp_name:"张三"},
        // {group_id:1,emp_id:6,emp_name:"张三"},
        // {group_id:1,emp_id:7,emp_name:"张三"}
    ])

    const showPopup = ref(false)

    const instance = getCurrentInstance()
    onLoad(async ()=>{
        await CheckToken()
        const channel = instance.proxy.getOpenerEventChannel()
        channel.on('sendData',async data=>{
            if(data.group_name!="")
            {
                group_name.value = data.group_name;
            }
            if(data.group_id!="")
            {
                group_id.value = data.group_id;
            }
            if(data.empData)
            {
                empData.value = data.empData;
            }
        })
    })

    async function onGetGroupEmp(condition,conditionData)
    {
        if(conditionData=="" || conditionData==undefined) return;
        const res = await GetUsersAll(condition,conditionData)
        if(res.data.status===0)
        {
            queryEmp.value.length=0;
            queryEmp.value = res.data.data[0];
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

    async function onModifyEmp(empid,index)
    {
        const empindex = empData.value.findIndex(x=>x.emp_id===empid)
        console.log(empindex)
        if(empindex>=0)
        {
            const emp = empData.value[empindex];
            empData.value.splice(empindex,1);
            empData.value.unshift(emp);
            queryEmp.value.length=0;
        }
        else
        {
            const res =await AddGroupEmp(group_id.value,empid)
            if(res.data.status===0)
            {
                empData.value.unshift({group_id:group_id.value,emp_id:empid,emp_name:queryEmp.value[index].emp_name});
                queryEmp.value.length=0;
            }
            else
            {
                uni.showToast({
                    title:res.data.msg,
                    icon:'fail',
                    duration:1000
                })
            }
        }
    }
    
    function onClearQueryEmp()
    {
        queryEmp.value.length=0;
    }

    async function checkboxChange(empid,index)
    {
        const res =await DeleteGroupEmp(group_id.value,empid)
        if(res.data.status===0)
        {
            empData.value.splice(index,1);
            queryEmp.value.length=0;
        }
        else
        {
            uni.showToast({
                title:res.data.msg,
                icon:'fail',
                duration:1000
            })
        }
    }

    function onNavigator()
    {
        uni.navigateTo({
			url:"../../pages/group-details/group-details",
			success: (nares) => {
    			nares.eventChannel.emit('sendData', { group_id:group_id.value,group_name:group_name.value})
  			}
		})
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .group-details-modify{
        margin:25rpx;
        .query-tab{
            border:1px solid $lux-primary-l;
            border-radius: 10rpx;
            display: flex;
            align-items: center;
            justify-content: center;
            width: 100%;
            height:70rpx;
            
            .querycondition{
                border:none;
            }
            .queryinput{
                height:100%;
            }
            .query-btn{
                background:$lux-primary-l;
                height:70rpx;
                width:100rpx;
                display: flex;
                align-items: center;
                justify-content: center;
                color:$background-black-1;
                border-radius:0rpx 10rpx 10rpx 0rpx;
            }
        }

        .query-emp{
            border: 1px solid $background-black-4;
            position: absolute;
            z-index: 99;
            width: 700rpx;
            // top:0;
            .query-emp-item{
                height: 60rpx;
                background-color: white;
                border-bottom: 2px solid $background-black-1;
                padding-left: 20rpx;
                display: flex;
                align-items: center;
            }
            .query-emp-item:last-child{
                border-bottom: none;
            }
        }

        .query-chb{
            margin-top: 20rpx;
            label{
                display:flex;
                align-items: center;
                height: 70rpx;
                border-bottom: 2px solid $background-black-1;
                
            }
        }
    }
</style>