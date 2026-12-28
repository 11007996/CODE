<template>
    <view class="index-tasks" :style="{ backgroundColor: bgColor }" @click="onClickTask">
        <p class="title">{{ props.title }}</p>
        <p class="content">{{props.content}}</p>
        <view class="annex">
            <view class="annex-left">
            <text >{{ props.end_time }}</text>
			<uni-rate class="rate" :readonly="true" size="15" :value=props.importance />
            </view>
            <text class="annex-right">{{ props.emp_name }}</text>
        </view>
    </view>
</template>

<script setup>
import {ref,reactive, computed} from 'vue'
import {CheckToken} from '../../api/base'
import { onLoad } from '@dcloudio/uni-app';
    const props = defineProps({
        derive_task_id:{
                    type:String,
                    default:"",
                    required:true
        },
        title:{
                    type:String,
                    default:"",
                    required:true
        },
        content:{
                type:String,
                default:"",
                required:true
        },
        end_time:{
                type:String,
                default:null,
                required:true
        },
        importance:{
                type:Number,
                default:"",
                required:true
        },
        interval:{
            type:Number,
            default:"",
            required:true
        },
        emp_name:{
            type:String,
            default:null,
            required:true
        },
        status:{
            type:String,
            default:null,
            required:true
        }
    })

    const bgColor = computed(() => {
        if (props.interval <= 0){
            return '#ffcccc'  // 大红色 - 已超时
        }
        else if (props.interval <= 1) {
            return '#ffe6e6'  // 红色 - 已超时
        } else if (props.interval <= 2) {
            return '#fff4e6' // 橙色 - 剩余不足 1 天
        } else {
            return '#f5f5f5' // 默认灰色
        }
    })
    onLoad(async ()=>{
        await CheckToken()
    })

    function onClickTask()
    {
        uni.navigateTo({
			url:"../../pages/task-details/task-details",
			success: (res) => {
    			res.eventChannel.emit('sendData', { taskdata:{
                    derive_task_id:props.derive_task_id,
                    title:props.title,
                    content:props.content,
                    end_time:props.end_time,
                    importance:props.importance,
                    importance:props.importance,
                    interval:props.interval,
                    emp_name:props.emp_name,
                    status:props.status
                }})
  			}
		})
    }

</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .index-tasks{
        height: 200rpx;
        border: 1rpx solid $lux-primary-l;
        background-color: $background-black-1;
        box-shadow: 0px 2px 5px 1px $shadow-black-1;
        border-radius: 10rpx;
        margin-bottom: 20rpx;
        position:relative;
        .title{
            font-weight: 500;
            font-size: large;
            margin:0rpx 25rpx 0rpx 25rpx;
        }
        .content{
            word-break: break-all;
            overflow: hidden;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            margin:0rpx 25rpx 25rpx 25rpx;
        }
        .annex{
            display:flex;
            align-items: center;
            justify-content: space-between;
            .annex-left{
                display:flex;
                align-items: center;
                position:absolute;
                bottom: 10rpx;
                margin-left: 25rpx;
                text{
                    margin-right:30rpx; 
                    font-size:25rpx;
                    color: gray;
                }
            }
            .annex-right{
                display:flex;
                align-items: center;
                position:absolute;
                right: 30rpx;
                bottom: 10rpx;
                margin-left: 25rpx;
                color: gray;
                font-size:25rpx;
            }
        }
    }
</style>