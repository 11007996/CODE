<template>
    <custom-nav-bar class="nav-bar" :title="'群组导航'" :iconsize="23"  @onNavigator="onNavigator">
        <template v-slot:right>
            <uni-icons type="plus" size="23"  @click="onAddGroup"></uni-icons>
        </template>
    </custom-nav-bar>
    <view class="group">
        <view class="query-tab">
            <view class="querycondition"><uni-data-select  v-model="condition" :localdata="queryitem" hideRight="true" mode="none"></uni-data-select></view>
			<input class="queryinput" focus v-model="conditionData" @blur="onGetGroupByName(condition,conditionData)"/>
            <view class="query-btn" @click="onGetGroupByName(condition,conditionData)">
                <uni-icons type="search" color="white" size="30"></uni-icons>
            </view>
        </view>
        <view class="groupView">
            <view class="group-item" v-for="(item) in groupData" :key="item.group_id" @click="onGroupDetails(item.group_id,item.group_name)">
                <text class="group-text">{{ item.group_name }}</text>
                <uni-icons type="right" size="25" color="#ccc"></uni-icons>
            </view>

        </view>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import { onLoad } from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {GetGroups,GetGroupByName,AddGroup} from '../../api/basedata'


    const queryitem = ref([
        {"value": "group_name","text": "群组名称","disable": false}
    ])
    const condition = ref("group_name")
    const conditionData = ref("")

    const groupData=ref([])

    onLoad(async ()=>{
        await CheckToken()
        if(conditionData.value!="") return;
        const res = await GetGroups(uni.getStorageSync('userId'))
        if(res.data.status===0)
        {
            groupData.value.length=0;
            res.data.data[0].map((e)=>{
                groupData.value.push(e)
            })
            return;
        }
        else
        {
            uni.showToast({
                title:res.data.msg,
                icon:'fail',
                duration:1000
            })
        }
    })

    async function onGetGroupByName(condition,conditionData)
    {
        if(conditionData=="")
        {
            try{
                const res = await GetGroups(uni.getStorageSync('userId'))
                if(res.data.status===0)
                {
                    groupData.value.length=0;
                    res.data.data[0].map((e)=>{
                        groupData.value.push(e)
                    })
                    return;
                }
                else
                {
                    uni.showToast({
                        title:res.data.msg,
                        icon:'fail',
                        duration:1000
                    })
                    return;
                }
            }
            catch(err)
            {
                uni.showModal({
                    title:'提示',
                    content:err,
                    showCancel:false
                })
            }
        }

        try{
            const res = await GetGroupByName({
                condition:condition,
                conditionData:conditionData,
                emp_id:uni.getStorageSync('userId'),
                funPage:'group'
            })
            if(res.data.status===0)
            {
                groupData.value.length=0
                res.data.data[0].map((e)=>{
                    groupData.value.push(e)
                })
                return;
            }
            else
            {
                uni.showModal({
                    title:"提示",
                    content:res.data.msg,
                    showCancel:false
                })
                return;
            }
        }
        catch(err)
        {
            uni.showModal({
                    title:"提示",
                    content:err,
                    showCancel:false
                })
                return;
        }
    }

    async function onAddGroup()
    {
        let groupname = "";
        uni.showModal({
            title:"新建群组",
            editable:true,
            placeholderText:"请输入群组名",
            success:async function(res){
                if(res.confirm)
                {
                    const groupname = res.content;
                    const groupRes = await AddGroup(groupname,uni.getStorageSync('userId'))
                    if(groupRes.data.status===0)
                    {
                        uni.navigateTo({
		                	url:"../../pages/group-details-modify/group-details-modify",
		                	success: (nares) => {
    	                		nares.eventChannel.emit('sendData', { group_id:groupRes.data.data[0],group_name:groupname})
  		                	}
		                })
                    }
                    else
                    {
                        uni.showModal({
                            title:"提示",
                            content:groupRes.data.msg,
                            showCancel:false
                        })
                    }
                }
                else
                {
                    return;
                }
            }
        })
        
    }

    function onGroupDetails(groupid,groupname)
    {
        uni.navigateTo({
			url:"../../pages/group-details/group-details",
			success: (nares) => {
    			nares.eventChannel.emit('sendData', { group_id:groupid,group_name:groupname})
  			}
		})
    }

    function onNavigator()
    {
        uni.reLaunch({
			url:"../../pages/workbenches/workbenches",
		})
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .group{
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
				width: 150rpx;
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
        .groupView{
            margin-top: 20rpx;
            border-radius: 10rpx;
            overflow: hidden;
            .group-item{
                display: flex;
                align-items: center;
                justify-content: space-between;
                padding-left: 30rpx;
                padding-right: 20rpx;
                background-color: $background-black-1;
                height: 80rpx;
                border-bottom: 2rpx solid $background-black-3;
                .group-text{
                    font-size:30rpx;
                }
            }
            .group-item:last-child{
                border-bottom:none;
            }
        }
    }
    
</style>