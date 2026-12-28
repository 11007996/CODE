<template>
    <view class="terminate-task">
        <view class="notask" v-if="taskList.length===0">-- 无任务 --</view>
        <uni-swipe-action>
            <uni-swipe-action-item class="swipe-item" v-for="item in taskList" :key="item.task_id">
                <view class="taskList-item">
                    <view class="taskList-item-top">
                        <text class="taskList-item-title">{{ item.title }}</text>
                        <text class="taskList-item-time">{{ item.create_time }}</text>
                    </view>
                    <view class="taskList-item-bottom">{{ item.content }}</view>
                </view>
                <template v-slot:right>
					<view class="slot-button">
                        <text v-if="item.status==='Ongoing' && item.frequencyType!=='once'" class="slot-button-suapend" @click="onSuapendTask(item.task_id)">暂停</text>
                        <text v-if="item.status==='Suapend' && item.frequencyType!=='once'" class="slot-button-Enable" @click="onEnableTask(item.task_id)">启用</text>
                        <text class="slot-button-end"  @click="onEndTask(item.task_id)">终止</text>
                    </view>
				</template>
            </uni-swipe-action-item>
        </uni-swipe-action>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import {CheckToken} from '../../api/base'
    import {GetTerminateTask,SuapendTask,EnableTask,EndTask} from '../../api/basedata'
    import { onLoad } from '@dcloudio/uni-app';
    const taskList = ref([
        // {task_id:1,title:"werhtyu",content:"srgre",create_time:"2026-09-07",status:"Ongoing",frequencyType:"hour"}
    ])
    onLoad(async ()=>{
        await CheckToken()
        try{
            const res = await GetTerminateTask(uni.getStorageSync('userId'))
            if(res.data.status ===0 && res.data.data.length>0)
            {
                taskList.value.length =0;
                taskList.value = res.data.data[0];
            }
            else if(res.data.status ===0)
            {
                taskList.value.length =0;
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

    async function onSuapendTask(taskid)
    {
        try{
            const res = await SuapendTask(taskid,uni.getStorageSync('userId'))
            if(res.data.status ===0)
            {
                uni.showToast({
                    title:"暂停OK",
                    icon:'success',
                    duration:1000,
                    success:function()
                    {
                        const idx = taskList.value.findIndex((x)=>x.task_id===taskid)
                        taskList.value[idx].status="Suapend"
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
                content:err,
                showCancel:false
            })
        }
    }

    async function onEnableTask(taskid)
    {
        try{
            const res = await EnableTask(taskid,uni.getStorageSync('userId'))
            if(res.data.status ===0)
            {
                uni.showToast({
                    title:"启用OK",
                    icon:'success',
                    duration:1000,
                    success:function()
                    {
                        const idx = taskList.value.findIndex((x)=>x.task_id===taskid)
                        taskList.value[idx].status="Ongoing"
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
                content:err,
                showCancel:false
            })
        }
    }


    async function onEndTask(taskid)
    {
        try{
            const res = await EndTask(taskid,uni.getStorageSync('userId'))
            if(res.data.status ===0)
            {
                uni.showToast({
                    title:"删除OK",
                    icon:'success',
                    duration:1000,
                    success:function()
                    {
                        taskList.value.splice(taskList.value.findIndex((x)=>x.task_id===taskid),1)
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
                content:err,
                showCancel:false
            })
        }
    }
</script>


<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .terminate-task{
        margin:25rpx;
        .swipe-item{
            border-bottom: 1px solid $background-black-3;
            .taskList-item{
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
                    color:$background-black-5;
                    padding-left: 10rpx;
                    width: 600rpx;          
                    white-space: nowrap;   
                    overflow: hidden;      
                    text-overflow: ellipsis;
                    padding-bottom: 10rpx;
                }
            }
            .slot-button{
                display: flex;
                align-items: center;
                .slot-button-suapend,.slot-button-Enable{
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    background-color: $background-yellow-1;
                    width: 150rpx;
                    height: 100%;
                }
                .slot-button-end{
                    display: flex;
                    align-items: center;
                    justify-content: center;
                    background-color: $background-red-2;
                    width: 150rpx;
                    height: 100%;
                    margin-left: 1rpx;
                }
            }
        }
        .swipe-item:first-child{
            border-top: 1px solid $background-black-3;
        }
        .notask{
            color: #ccc;
            font-size: 30rpx;
            display: flex;
            justify-content: center;
            margin-top: 300rpx;
        }
    }
</style>