<template>
    <view class="modify-notice">
        <uni-swipe-action>
			<uni-swipe-action-item class="swipe-item" v-for="item in noticeData" :key="item.notice_id">
				<view class="content-box">
                    <view class="content-text" @click="onModify(item.notice_id,item.notice)">
						<uni-icons type="notification" size="20"></uni-icons>
						<view class="content-text-1">{{item.notice}}</view>
					</view>
					<!-- <uni-notice-bar class="content-text" show-icon scrollable speed=100 single  :text=item.notice  @click="onModify(item.notice_id,item.notice)"/> -->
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
        // {notice_id:1,notice:"sergthfykhisthy"},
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
			url:"../../pages/modify-notice-details/modify-notice-details?notice_id="+notice_id,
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
            height: 70rpx;
            padding-left: 10rpx;
            .content-box{
                width:100%;
                padding-right: 10rpx;
				height: 70rpx;
				display:flex;
				align-items: center;
				.content-text{
					background-color: #FFF9EA;
					height: 70rpx;
					display:flex;
					align-items: center;
					padding: 20rpx 20rpx 20rpx 20rpx;
					flex: 1;
					min-width: 0;
					width: 100%;
					.content-text-1{
						margin-left: 5rpx;
						white-space: nowrap;
						overflow: hidden;
						text-overflow: ellipsis;
						
					}
				}
				
            }
            .slot-button{
                display: flex;
                align-items: center;
                justify-content: center;
                background-color:$background-red-2 ;
                width:100rpx;
				height: 70rpx;
                color: white;
            }
        }
    }
</style>