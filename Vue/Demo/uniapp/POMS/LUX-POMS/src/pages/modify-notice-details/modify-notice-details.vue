<template>
    <custom-nav-bar class="nav-bar" :title="'修改公告'" :iconsize="23"  @onNavigator="onNavigator">
        <template v-if="noticeText!==''" v-slot:right>
            <uni-icons type="checkmarkempty" size="23"  @click="onModifyNotice"></uni-icons>
        </template>
    </custom-nav-bar>
    <view class="modify-notice-details">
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
    onLoad(async (data)=>{
        await CheckToken()

		if(data.notice_id===0) return;
		noticeId.value = data.notice_id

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
                    duration:3000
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
                uni.showToast({
                    title:"修改OK",
                    icon:'success',
                    duration:1000
                })

                setTimeout(() => {
                    uni.navigateTo({
                        url:'../../pages/modify-notice/modify-notice'
                    })
                }, 1000);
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