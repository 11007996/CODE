<template>
    <view class="trace-derivetask">
        <view class="query-tab">
            <uni-datetime-picker v-model="queryTime" type="daterange" 
            :border="false" :clear-icon="false"
            :start= "Date.now()-24 * 3600 * 1000 * 365"
			:end="Date.now()+24 * 3600 * 1000 * 31"
            @change="onQuery" />
            <uni-icons type="search" size="30" @click="onQuery"></uni-icons>
        </view>
        <view class="derivetask">
            <view class="derivetask-item" :class="item.status" v-for="item in showDeriveTask" :key="item.derive_task_id" @click="onReviewDerive(item.derive_task_id)">
                <view class="item-text">
                    <view class="item-name">{{ item.emp_name }}</view>
                    <view class="item-time">{{ item.end_time }}</view>
                    <view class="item-status">{{ transTaskStatus(item.status) }}</view>
                    <view class="item-review">{{ (item.review===0 || item.review==="") && item.status=="Complete"?"待审核":"" }}</view>
                </view>
                <view class="item-icon" v-if="item.down_task_id!==0">
                    <uni-icons type="right" size="25" color="#ccc" @click.stop="onGoDownTask(item.down_task_id)">
                </uni-icons></view>
            </view>
            <uni-pagination :current="currentPage" :total="deriveTaskData.length" :pageSize=pageSize  @change="onChange" />
        </view>
    </view>
</template>

<script setup>
// Date.now()-24 * 3600 * 1000 * 365
    import {ref} from 'vue'
    import {getCurrentInstance} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {transTaskStatus,GetDeriveTaskByTask} from '../../api/basedata'
    
    const main_task_id = ref(0)
    const currentPage = ref(1)
    const pageSize = 15
    // const queryTime = ref([Date.now()-24 * 3600 * 1000, Date.now()])
    const queryTime = ref([])
    const deriveTaskData = ref([
        // {derive_task_id:0,emp_name:"张三",end_time:"2026-02-01 8:00:00",status:"Ongoing",down_task_id:1,""},
        // {derive_task_id:1,emp_name:"李四",end_time:"2026-02-02 8:00:00",status:"Complete",down_task_id:0},
        // {derive_task_id:2,emp_name:"李四",end_time:"2026-02-02 8:00:00",status:"Complete",down_task_id:0},
        // {derive_task_id:3,emp_name:"李四",end_time:"2026-02-02 8:00:00",status:"Complete",down_task_id:0},
        // {derive_task_id:4,emp_name:"李四",end_time:"2026-02-02 8:00:00",status:"Complete",down_task_id:0}

    ])
    const showDeriveTask = ref([])
    const instance = getCurrentInstance()
    onLoad(async ()=>{
        await CheckToken()
        const channel = instance.proxy.getOpenerEventChannel()
        channel.on('sendData',async data=>{
            if(data.main_task_id)
            {
                main_task_id.value=data.main_task_id
            }
        })
        try{
            const res = await GetDeriveTaskByTask(main_task_id.value,null,null)
            if(res.data.status===0 && res.data.data[0]!==undefined)
            {
                deriveTaskData.value=res.data.data[0]
                showDeriveTask.value = deriveTaskData.value.slice((currentPage.value-1) * pageSize,(currentPage.value-1) * pageSize+pageSize);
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
        try{
            if(queryTime.value.length===0) return
            const res = await GetDeriveTaskByTask(main_task_id.value,queryTime.value[0],queryTime.value[1])
            if(res.data.status===0 && res.data.data[0]!==undefined)
            {
                deriveTaskData.value = res.data.data[0]
                showDeriveTask.value = deriveTaskData.value.slice((currentPage.value-1) * pageSize,(currentPage.value-1) * pageSize+pageSize);
            }
            else
            {
                deriveTaskData.value.length=0
                showDeriveTask.value.length=0
            }

        }catch(err)
        {
            uni.showModal({
                title:"提示",
                content:err,
                showCancel:false
            })
        }
    }

    function onReviewDerive(derive_task_id)
    {
        uni.navigateTo({
            url:"../../pages/derivetask-details/derivetask-details",
            success: (res) => {
    			res.eventChannel.emit('sendData', { derive_task_id:derive_task_id})
  			}
        })
    }

    function onGoDownTask(down_task_id)
    {
        uni.navigateTo({
            url:"../../pages/publish-task/publish-task",
            success: (res) => {
    			res.eventChannel.emit('sendData', { main_task_id:down_task_id})
  			}
        })
    }

    function onChange(e)
    {
        showDeriveTask.value = deriveTaskData.value.slice((e.current-1) * pageSize,(e.current-1) * pageSize+pageSize);
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .trace-derivetask{
        margin:25rpx;
        .query-tab{
            display: flex;
            align-items: center;
            background-color: $background-black-3;
            border:3px solid $background-black-3;
            border-radius: 10rpx;
        }
        .derivetask{
            .derivetask-item{
                display: flex;
                align-items: center;
                justify-content: space-between;
                padding-right: 10rpx;
                padding-left: 20rpx;
                background-color: $background-black-3;
                margin-bottom: 3rpx;
                border-radius: 10rpx;
                .item-text{
                    display: flex;
                align-items: center;
                justify-content:space-around;
                }

                height: 80rpx;
                .item-name{
                    margin-right: 20rpx;
                }
                .item-time{
                    margin-right: 20rpx;
                }
                .item-status{
                    margin-right: 20rpx;
                }
            }
            .derivetask-item:first-child{
                margin-top: 20rpx;
            }
            .Ongoing{
                background-color: $background-red-1;
            }
        }

    }
</style>