<template>
    <view class="derivetask-details">
        <view class="title">
            <view class="title-left">{{ deriveTaskData.title }}</view>
            <view class="title-right">{{ deriveTaskData.end_time }}</view>
        </view>
        
        <view class="content">{{ deriveTaskData.content }}</view>
        
        <view class="complete-time" v-if="deriveTaskData.complete_time!=''">完成时间：{{ deriveTaskData.complete_time }}</view>
        <view class="img" v-if="deriveTaskData.imgPath.length>0 && deriveTaskData.complete_time!=''">
            <view class="img-text">图片验证</view>
             <image  class="img-item" v-for="(item,index) in deriveTaskData.imgPath" :key="index" :src="apiurl+item" mode="aspectFit" @click="onEnlargeImg(apiurl+item)"/>
        </view>
        <view class="feedback" v-if="deriveTaskData.complete_time!=''">
            <view class="feedback-text">反馈</view>
            <view class="feedback-content">{{ deriveTaskData.feedback }}</view>
        </view>
        
        <view class="review" v-if="deriveTaskData.complete_time!=''">
            <view class="review-text">审核</view>
            <view class="review-rate">
                    <uni-rate class="review-rate-star" :size="24" v-model="deriveTaskData.review" :touchable="false" margin="40" :disabled="rateDisable" disabledColor="#ffca3e" @change="onRateChange"/>
                    <uni-icons v-if="showReview" class="review-rate-center" type="checkmarkempty" color="white"  size="30" @click="onCenterReview"></uni-icons>
            </view>
        </view>

        <uni-popup ref="popup" background-color="#fff" @maskClick="maskClick">
			<view class="popup-content">
                <image class="popup-img" :src=popupImg mode="widthFix"/>
            </view>
		</uni-popup>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import {getCurrentInstance} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {apiurl} from '../../utils/config'
    import {CheckToken} from '../../api/base'
    import {GetDevireTaskById,ReviewDeriveTask} from '../../api/basedata'

    const showReview = ref(false)
    const rateDisable = ref(false)
    const popupImg = ref("")
    const popup = ref(null);

    // const deriveTaskData = ref({
    //     title:"TEST",
    //     content:"TEST任务",
    //     end_time:"2026-12-11",
    //     complete_time:"2026-12-12",
    //     down_task_id:0,
    //     review:1,
    //     imgPath:['/task-files/images/2612150852494/b9ec6b6b11e540f5a96126face6279ee.png',"/task-files/images/2612150852494/11111111.jpg"],
    //     feedback:"完成任务"
    // })

    const deriveTaskData = ref({
        title:"",
        content:"",
        end_time:"",
        complete_time:"",
        down_task_id:0,
        review:0,
        imgPath:[],
        feedback:""
    })

    let derive_task_id = 0;


    const instance = getCurrentInstance()
    onLoad(async ()=>{
        await CheckToken()
        const channel = instance.proxy.getOpenerEventChannel()
        channel.on('sendData',async data=>{
            if(data.derive_task_id)
            {
                derive_task_id = data.derive_task_id
            }
        })
        try
        {
            const res = await GetDevireTaskById(derive_task_id)
            if(res.data.status===0)
            {
                deriveTaskData.value = res.data.data[0]
                if(deriveTaskData.value.review!==0)
                {
                    showReview.value = false;
                    rateDisable.value = true;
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
            uni.showModal({
                title:"提示",
                content:err,
                showCancel:false
            })
        }
    })

    async function onCenterReview()
    {
        try{
            const res = await ReviewDeriveTask(derive_task_id,deriveTaskData.value.review)
            if(res.data.status===0)
            {
                showReview.value = false;
                rateDisable.value = true;
                uni.showToast({
                    title:"审核完成",
                    icon:'success',
                    duration:1000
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
    function onRateChange()
    {
        if(deriveTaskData.value.review>0)
        {
            showReview.value = true;
        }
        else
        {
            showReview.value = false;
        }
    }

    function onEnlargeImg(path)
    {
        // return
        if(popupImg.value==="")
        {
            popupImg.value = path
        }
        popup.value.open('center');
    }

    function maskClick()
    {
        if(popupImg.value!=="")
        {
            popupImg.value = ""
        }
    }
</script>

<style lang="scss">
@import '../../static/style/base-style.scss';
    .derivetask-details{
        margin: 25rpx;
        .title{
            display: flex;
            align-items: center;
            justify-content: space-between;
            border-bottom: 10rpx solid $lux-primary-l;
            margin-bottom: 20rpx;
            .title-left{
                font-size: 50rpx;
                padding-left: 20rpx;
            }
            .title-right{
                font-size: 30rpx;
                padding-right: 20rpx;
            }
        }
        .complete-time{
            margin-top:100rpx;
        }
        .img{
            margin-top:30rpx;
            .img-text{
                font-size: 30rpx;
                margin-bottom: 20rpx;
            }
            .img-item{
                width: 200rpx;
                height: 200rpx;
                border:6rpx dashed $lux-primary-l;
                border-radius: 15rpx;
                margin: 10rpx;
            }
        }
        .content{
            white-space: pre-line;
            max-height: 400rpx;
            min-height: 200rpx;
            padding:25rpx;
            // border: 1rpx solid $lux-primary-l;
            border-radius: 10rpx;
            background-color: $background-black-1;
            box-shadow: 0px 0px 0px 1px $shadow-black-1;
            margin-bottom: 20rpx;
            word-wrap: break-word;   /* 允许长单词内部换行 */
            word-break: normal;
        }
        .feedback{
            margin-top:30rpx;
            .feedback-text{
                font-size: 30rpx;
                margin-bottom: 20rpx;
                margin-top: 20rpx;
            }
            .feedback-content{
                max-height: 400rpx;
                min-height: 200rpx;
                padding:25rpx;
                border-radius: 10rpx;
                background-color: $background-black-1;
                box-shadow: 0px 0px 0px 1px $shadow-black-1;
                margin-bottom: 20rpx;
                word-wrap: break-word;
                word-break: normal;
            }
        }
        .review{
            .review-text{
                font-size: 30rpx;
                margin-bottom: 20rpx;
                margin-top: 20rpx;
            }
            .review-rate{
                display: flex;
                justify-content: center;  // 水平居中
                align-items: center;      // 垂直居中
                flex-direction: column;
                .review-rate-star{
                   margin-left: 70rpx;
                }
                .review-rate-center{
                    margin-top: 50rpx;
                    background-color: $lux-primary-l;
                    width: 200rpx;
                    height: 80rpx;
                    border-radius: 40rpx;
                    display: flex;
                    justify-content: center;
                    align-items: center; 
                }
            }
            
        }
        
        .imgLarger{
            position: fixed;            // ✅ 相对于视口定位
    top: 0;
    left: 0;
    right: 0;
    bottom: 0;
    z-index: 999;
    
    display: flex;
    justify-content: center;
    align-items: center;
    
    // background: rgba(0,0,0,0.9);
        }
    }
</style>