<template>
    <view class="modify-notice-details">
        <uni-nav-bar v-if="noticeText!==''" left-icon="left" right-icon="checkmarkempty" title="发布公告" @clickRight="onModifyNotice" @clickLeft="onNavigator"/>
        <uni-nav-bar v-else left-icon="left" title="发布公告" @clickRight="onModifyNotice" @clickLeft="onNavigator"/>
        <textarea class="input-text" v-model=noticeText maxlength="200"></textarea>
    </view>
</template>

<script setup>
    import {ref,getCurrentInstance} from 'vue'
    import {CheckToken} from '../../api/base'
    import { onLoad } from '@dcloudio/uni-app';
    import {UpdateNotice,GetNoticeById} from '../../api/basedata'
    const noticeId = ref(0)
    const noticeText = ref("")

    const instance = getCurrentInstance()
    onLoad(async ()=>{
        await CheckToken()
        const channel = instance.proxy.getOpenerEventChannel()
        channel.on('sendData',async data=>{
            if(data.notice_id===0) return;
            noticeId.value = data.notice_id
        })
        try{
            const res =await GetNoticeById(noticeId.value)
            if(res.data.status===0)
            {
                if(res.data.data[0]!=undefined)
                {
                    noticeText.value = res.data.data[0]
                }
            }
            else
            {
                uni.showToast({
                    title:res.data.msg,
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


    async function onModifyNotice()
    {
        try
        {
            const res =await UpdateNotice(noticeText.value,noticeId.value,uni.getStorageSync('userId'))
            if(res.data.status===0)
            {
                uni.reLaunch({
                    url:'../../pages/modify-notice/modify-notice',
                    success:async function ()
                    {
                        uni.showToast({
                            title:"修改OK",
                            icon:'success',
                            duration:1000
                        })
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

    function onNavigator()
    {
        uni.navigateBack()
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .modify-notice-details{
        margin: 25rpx;
        .input-text{
            border-radius: 10rpx;
            border: 1rpx solid $lux-primary;
            height:500rpx;
            width:auto;
            padding:10rpx;
        }
    }
</style>