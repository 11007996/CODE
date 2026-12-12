<template>
    <view class="mine-info">
        <view class="items1">
            <view class="mine-item" @click="toPwd">修改密码</view>
            <view class="mine-item" @click="onExitLogin">退出登陆</view>
        </view>
    </view>
</template>

<script setup>
    function toPwd(){
        uni.navigateTo({
		  	url:"../../pages/mine-change-pwd/mine-change-pwd",
		  	success: (res) => {
      			res.eventChannel.emit('sendData', {empno: uni.getStorageSync('userNo') })
  	  		}
		  })
    }

    function onExitLogin()
    {
        uni.clearStorageSync()
        uni.reLaunch({
            url:'../../pages/login/login'
        })
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .mine-info{
        margin: 25rpx 0rpx 25rpx 0rpx;
        background-color: $background-black-1;
        .items1{
            .mine-item{
                padding: 20rpx;
                border-bottom: 1px solid $background-black-3;
            }
            .mine-item:last-child{
            border-bottom:none;
        }
        }
    }
</style>