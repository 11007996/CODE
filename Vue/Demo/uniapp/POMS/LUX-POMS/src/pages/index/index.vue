<template>
   <view class="index">
    <view class="notice">
      <headline v-if="notices.length>0" class="headline" :head="'消息公告'" :annex="'详情'" @onMore="showNotice"></headline>
      <uni-popup class="notice-popup" ref="popup" type="message">
        <view class="popup-border">
          <view class="popup-title">消息公告</view>
        <view class="popup-content" v-html="popupNotice"></view>
        </view>
        
      </uni-popup>
      <view v-if="notices.length>0" class="notice-contents">
      <swiper class="swiper" circular vertical="true" autoplay=true interval=5000
				duration=500>
				<swiper-item v-for="item in notices"  :key=item.notice_id>
					<view class="swiper-item uni-bg-red">{{item.notice}}</view>
				</swiper-item>
			</swiper>
    </view>
    </view>
    <view class="task">
      <headline v-if="tasks.length>0" class="headline" :head="'任务列表'" :annex=tasks.length @onMore="showTask"></headline>
      <view class="task-contents">
        <scroll-view :scroll-top="scrollTop" scroll-y="true" class="task-scroll-Y">
					<index-tasks v-for="item in tasks" class="task-contents-item" :key=item.id :derive_task_id="item.derive_task_id" :title=item.title :content=item.content :end_time=item.end_time :emp_name=item.emp_name :importance=item.importance :interval=item.interval></index-tasks>
				</scroll-view>
      </view>
    </view>
    <!-- <my-tabbar class="my-tabbar"></my-tabbar> -->

   </view>
</template>

<script setup>
import { onLoad,onPullDownRefresh } from '@dcloudio/uni-app';
import {CheckToken} from '../../api/base'
import {GetCurTaskByEmp,GetNotice} from '../../api/basedata'
import{ref,reactive,computed} from 'vue'
const popup = ref(null);

const notices = ref(
  [
    // {"notice_id":1,"notice":"你可能有很多次想要在一个组件的根元素上直接监听一个原生事件"},
    // {"notice_id":2,"notice":"你可能有很多次想要在一个组件的根元素上直接监听一个原生事件"},
  ]
);

const tasks = ref(
  [
    // {"derive_task_id":1,"title":"巡检","content":"你可能有很多次想要在一个组件的根元素上直接监听一个原生事件你可能有很多次想要在一个组件的根元素上直接监听一个原生事件","end_time":"2026-10-11 08:00:00","emp_name":"郭明辉","importance":3,"interval":2},
    // {"derive_task_id":1,"title":"巡检","content":"你可能有很多次想要在一个组件的根元素上直接监听一个原生事件你可能有很多次想要在一个组件的根元素上直接监听一个原生事件","end_time":"2026-10-11 08:00:00","emp_name":"郭明辉","importance":3,"interval":2},
  ]
);
  onLoad(async ()=>{
    //验证JWT
    const TokenRes = await CheckToken()
    if(TokenRes.data.status!==0) return 

    try
    {
      const res =  await GetNotice()
      if(res.data.status===0)
      {
        notices.value.length = 0;
        res.data.data[0].map((item)=>{
          notices.value.push(item)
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
    
    uni.startPullDownRefresh();
  })

    onPullDownRefresh(async ()=>{
      try
      {
        const res = await GetCurTaskByEmp(uni.getStorageSync('userId'))
        uni.stopPullDownRefresh();
        if(res.data.status===0)
        {
          if(res.data.data[0].length>0)
          {
            tasks.value.length=0;
            res.data.data[0].map((e)=>{
              tasks.value.push(e)
            })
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
      catch(err)
      {
        uni.stopPullDownRefresh();
        uni.showModal({
          title:"提示",
          content:err,
          showCancel:false
        })
      }
    })

  const popupNotice = computed(() => {
    let noticeStr="";
    for(var i =0;i<notices.value.length;i++)
    {
      noticeStr = noticeStr +"<p>"+ notices.value[i].notice + "</p><br>";
    }
    return noticeStr;
  })

  function showNotice()
  {
    popup.value.open('center');
  }

</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
  .index{
    .notice{
      margin:1rpx 25rpx 25rpx 25rpx;
      background-color: $background-black-1;
      box-shadow: 0px 2px 5px 1px $shadow-black-1;
      border-radius: 0 0 10rpx 10rpx;
      flex-shrink: 0;
      .notice-contents{
        border-width:0rpx 1rpx 1rpx 1rpx;
        margin-top: 0;
        border-radius: 0 0 10rpx 10rpx;
        border-style: solid;
        border-color: $lux-primary-l;
        overflow: hidden;
        max-height: 300rpx;
        .swiper{
          margin:10rpx 25rpx 25rpx 25rpx;
          .swiper-item{
            word-wrap: break-word;   /* 允许长单词内部换行 */
            word-break: normal; 
          }
        }
      }
    .notice-popup{
      .popup-border{
        background-color: white;
        margin:25rpx;
        border-radius: 20rpx;
        overflow: hidden;
        .popup-title{
          display: flex;
          justify-content: center;
          align-items: center;
          height: 100rpx;
          width: 100%;
          border-bottom:1px solid gray;
          font-size: 40rpx;
          color:$lux-primary;
          background-color: $background-black-1;
        }
        .popup-content{
            padding: 50rpx;
            max-height: 500rpx;
            min-height: 100rpx;
            width: 500rpx;
            overflow:scroll;
            background-color: $background-black-2;
            word-wrap: break-word;   /* 允许长单词内部换行 */
            word-break: normal;
      }
      }
      
    }
    }
    .task{
      margin-top: 1rpx;
      margin-left: 25rpx;
      margin-right:25rpx;
      margin-bottom: 0rpx;
      .task-contents{
        .task-scroll-Y{
          .task-contents-item:first-child
          {
            border-radius: 0rpx 0rpx 10rpx 10rpx;
          }
        }
      }
    }
  }
</style>
