<template>
    <view class="trace-task">
        <view class="query-tab">
            <!-- <text>发布时间:</text> -->
            <uni-datetime-picker v-model="queryTime" type="daterange" 
            :border="false" :clear-icon="false"
            :start= "Date.now()-24 * 3600 * 1000 * 365"
			:end="Date.now() + 24 * 3600 * 1000 * 31"
            @change="onQuery" />
            <uni-icons type="search" size="30" @click="onQuery"></uni-icons>
        </view>
        <view class="taskList">
            <view class="taskList-item" :class="item.status==undefined?'':item.status" v-for="item in taskList" :key="item.task_id" @click="onTaskDeatil(item.task_id)">
                <view class="taskList-item-top">
                    <text class="taskList-item-title">{{ item.title }}</text>
                    <text class="taskList-item-time">{{ item.create_time }}</text>
                </view>
                <view class="taskList-item-bottom">
                    <view class="taskList-item-bottom-text">{{ item.content }}</view>
                    <uni-icons class="taskList-item-bottom-icons" type="right" size="25" color="#ccc" @click.stop="onDerive(item.task_id)"></uni-icons>
                </view>
            </view>
        </view>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {GetTraceMainTask} from '../../api/basedata'
    const queryTime = ref([])
    const taskList = ref([
        // {task_id:1,title:"werhtyu",content:"srgre tjhrtsrgretsrgretjhrts rgretjhrretsrgretjhrtreretsrgretjhrtt",create_time:"2026-09-07",status:"Ongoing"},
        // {task_id:2,title:"werhtyu",content:"srgret jhrt",create_time:"2026-09-08",status:"Suapend"},
    ])
    

    onLoad(async ()=>{
        await CheckToken()
        try
        {
            const res =await GetTraceMainTask(uni.getStorageSync('userId'),queryTime.value)
             if(res.data.status===0)
             {
                taskList.value = res.data.data[0]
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
                content:err,
                showCancel:false
            })
        }
    })

    async function onQuery()
    {
        // console.log(queryTime.value) 
        // return;
        try
        {
            const res =await GetTraceMainTask(uni.getStorageSync('userId'),queryTime.value)
             if(res.data.status===0)
             {
                taskList.value = res.data.data[0]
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
                content:err,
                showCancel:false
            })
        }

    }

    function onTaskDeatil(taskid)
    {
        uni.navigateTo({
            url:"../../pages/publish-task/publish-task",
            success: (res) => {
    			res.eventChannel.emit('sendData', { main_task_id:taskid})
  			}
        })
    }

    function onDerive(taskid)
    {
        uni.navigateTo({
            url:"../../pages/trace-derivetask/trace-derivetask",
            success: (res) => {
    			res.eventChannel.emit('sendData', { main_task_id:taskid})
  			}
        })
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .trace-task{
        margin:25rpx;
        .query-tab{
            display: flex;
            align-items: center;
            background-color: $background-black-3;
            border:3px solid $background-black-3;
            border-radius: 10rpx;
            // border-bottom:3px solid $background-black-3;
        }
        .taskList{
            .taskList-item{
                border-bottom: 1px solid $background-black-3;
                .taskList-item-top{
                    display: flex;
                    align-items: center;
                    justify-content: space-between;
                    padding-left: 10rpx;
                    padding-right: 30rpx;
                    .taskList-item-title{
                        font-size: 35rpx;
                        color: $lux-primary;
                    }
                    .taskList-item-time{
                        color:$background-black-5;
                    }
                }
                .taskList-item-bottom{
                    display:flex;
                    align-items: center;
                    justify-content: space-between;
                    .taskList-item-bottom-text{
                        color:$background-black-5;
                        padding-left: 10rpx;
                        width: 600rpx;          
                        white-space: nowrap;
                        overflow: hidden;      
                        text-overflow: ellipsis;
                        padding-bottom: 10rpx;
                    }
                    .taskList-item-bottom-icons{
                        width:100rpx
                    }
                }
            }
        }

        .Ongoing{
            background-color: $background-red-1;
        }
        .taskList-item:first-child{
            margin-top: 30rpx;
            // border-top: 1px solid $background-black-3;
        }
    }
</style>