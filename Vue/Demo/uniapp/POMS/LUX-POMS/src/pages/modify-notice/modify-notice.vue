<template>
    <view class="modify-notice">
        <uni-swipe-action>
			<uni-swipe-action-item class="swipe-item" v-for="item in noticeData" :key="item.notice_id">
				<view class="content-box">
                    <uni-notice-bar class="content-text" show-icon scrollable speed=100 single  :text=item.notice  @click="onModify(item.notice_id,item.notice)"/>
				</view>
				<template v-slot:right>
					<view class="slot-button" @click="onDeleteNotice(item.notice_id)">
                        <text class="slot-button-text">删除</text>
                    </view>
				</template>
			</uni-swipe-action-item>
        </uni-swipe-action>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import {CheckToken} from '../../api/base'
    import { onLoad } from '@dcloudio/uni-app';
    import {GetNoticeByEmp,DeleteNotice} from '../../api/basedata'
    const noticeData = ref([
        // {notice_id:1,notice:"uni-app 版正式发布，开发一次，同时发布iOS、Android、H5、微信小程序、支付宝小程序、百度小程序、头条小程序等7大平台。"},
        // {notice_id:1,notice:"sergthfykhisthy"},
        // {notice_id:1,notice:"sergthfykhisthy"}
        ])
    onLoad(async ()=>{
        await CheckToken()
        try{
            const res = await GetNoticeByEmp(uni.getStorageSync('userId'),"modify-notice")
            if(res.data.status===0)
            {
                noticeData.value.length=0
                res.data.data[0].map((e)=>{
                    noticeData.value.push({notice_id:e.notice_id,notice:e.notice.replace("\n", " ")})
                })
            }
            else
            {
                uni.reLaunch({
                    url:'../../pages/workbenches/workbenches',
                    success:function()
                    {
                        uni.showToast({
                            title:res.data.msg,
                            duration:2000
                        })
                    }
                })
            }
        }
        catch{
            uni.showModal({
                title:"提示",
                content:res.data.msg,
                showCancel:false
            })
        }
    })

    function onModify(notice_id,notice)
    {
        uni.navigateTo({
			url:"../../pages/modify-notice-details/modify-notice-details",
			success: (res) => {
    			res.eventChannel.emit('sendData', { notice_id:notice_id,notice:notice})
  			}
		})
    }

    async function onDeleteNotice(notice_id)
    {
        try{
            const res = await DeleteNotice(notice_id, uni.getStorageSync('userId'), "modify-notice")
            if(res.data.status===0)
            {
                uni.showToast({
                    title:"删除成功",
                    icon:'success',
                    duration:1000
                })
                noticeData.value.splice(noticeData.value.findIndex((x)=>x.notice_id=notice_id),1)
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
        catch(err){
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
    .modify-notice{
        margin: 25rpx;
        .swipe-item{
            height: 90rpx;
            // background-color: $background-black-1;
            display:block;
            align-items: center;
            padding-left: 10rpx;
            
            margin-bottom:3rpx;
            .content-box{
                width:100%;
                height: 80rpx;
                padding-right: 10rpx;
            }
            .slot-button{
                display: flex;
                align-items: center;
                justify-content: center;
                background-color:$background-red-2 ;
                width:100rpx;
                color: white;
            }
        }
    }
</style>