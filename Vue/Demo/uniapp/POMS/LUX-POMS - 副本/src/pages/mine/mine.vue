<template>
    <view class="mine">
        <view class="business-card">
            <view class="business-card-img"><image class="card-img" :src="businessCard.avatar" mode="aspectFit"></image></view>
            <view class="username">{{businessCard.emp_name}}</view>
            <view class="usernodepart">
                <view class="userno">{{businessCard.emp_no}}</view>
                <view class="userdepart">{{businessCard.depart_name}}</view>
            </view>
            <view class="useremail">{{businessCard.email}}</view>
            
        </view>
        <view class="Navigation-tab">
            <view class="tab-item tab-item-click" @click="componentName='task'">我的任务</view>
            <view class="tab-item tab-item-click" @click="componentName='publish'">我的发布</view>
            <view class="tab-item tab-item-click" @click="componentName='info'">我的资料</view>
        </view>
        <view>
            <view v-if="componentName=='task'">
                <mine-task></mine-task>
            </view>
            <view v-else-if="componentName=='publish'">
                <mine-publish></mine-publish>
            </view>
            <view v-else-if="componentName=='info'">
                <mine-info></mine-info>
            </view>
        </view>
        
    </view>
</template>

<script setup>
    import{ref,reactive} from 'vue'
    import { onLoad } from '@dcloudio/uni-app';
    import {GetUserCard} from '../../api/basedata'
    import {CheckToken} from '../../api/base'
    const businessCard = reactive({
        "emp_no":"",
        "emp_name":"",
        "depart_name":"",
        "email":"",
        "avatar":""
    })
    const componentName=ref("task")

    onLoad(async ()=>{
        await CheckToken()
        try{
            const res = await GetUserCard(uni.getStorageSync('userId'))
            if(res.data.status===0)
            {
                let userno = res.data.data[0].emp_no
                let user = userno.substring(0,4)
                businessCard.emp_no = res.data.data[0].emp_no
                businessCard.emp_name = res.data.data[0].emp_name
                businessCard.depart_name = res.data.data[0].depart_name
                businessCard.email = res.data.data[0].email
                businessCard.avatar = "https://dcsfile.luxshare-ict.com/Upload/emp_photo2/"+user+"/"+userno+".jpg"
                console.log(businessCard.avatar)
            }
            else
            {
                uni.showToast({
                    title:res.data.msg,
                    icon:'error',
                    duration:2000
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

</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .mine{
        margin:25rpx 25rpx 25rpx 25rpx;
        .business-card{
            height:200rpx;
            background-color: $background-black-1;
            padding: 35rpx;
            border-radius: 10rpx 10rpx 0rpx 0rpx;
            position: relative;
            .business-card-img{
                .card-img{
                    width: 150rpx;
                    height: 200rpx;
                    position:absolute;
                    z-index: 99;
                    right: 25rpx;
                    top:15rpx;
                }
            }
            .username{
                font-size:55rpx;
            }
            .usernodepart{
                display:flex;
                align-items: center;
                margin-top: 40rpx;
                .userno{
                    margin-right: 50rpx;
                }
            }
            .useremail{
                margin-top: 5rpx;
            }
        }
        .Navigation-tab{
            display:flex;
            align-items: center;
             justify-content: space-between;
             .tab-item{
                display: flex;
                align-items: center;
                justify-content: center;
                width:calc(100%/3);
                height:70rpx;
                margin-top: 10rpx;
             }
             .tab-item:hover{
                border-bottom: 2px solid $lux-primary;
                background-color: $background-black-1;
             }
        }
    }
</style>