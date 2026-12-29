<template>
    <custom-nav-bar class="nav-bar" :title=group_name :iconsize="23"  @onNavigator="onNavigator">
        <template  v-if="noticeText.length>0" v-slot:right>
            <uni-icons type="checkmarkempty" size="23"  @click="onAddNotice"></uni-icons>
        </template>
    </custom-nav-bar>
    <view class="publish-notice">
        <textarea class="input-text" v-model=noticeText placeholder="请输入公告内容，最大200字符" maxlength="200"></textarea>
    </view>
</template>

<script setup>
    import {ref} from 'vue';
    import {AddNotice} from '../../api/basedata';
    import { onLoad } from '@dcloudio/uni-app';
    import {CheckToken} from '../../api/base';
    const noticeText = ref("")

    onLoad(async ()=>{
        await CheckToken();
    })
    async function onAddNotice()
    {
        try
        {
            const res =await AddNotice(noticeText.value,uni.getStorageSync('userId'))
            if(res.data.status===0)
            {
                uni.reLaunch({
                    url:'../../pages/workbenches/workbenches',
                    success:async function ()
                    {
                        uni.showToast({
                            title:"新增完成",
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
    .publish-notice{
        margin: 25rpx;
        .input-text{
            border-radius: 10rpx;
            border: 1rpx solid $lux-primary;
            height:500rpx;
            width:auto;
            padding:10rpx;
			font-size: 30rpx;
        }
    }
</style>