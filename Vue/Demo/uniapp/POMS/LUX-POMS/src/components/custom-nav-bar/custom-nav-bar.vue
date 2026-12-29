<template>
    <view class="custom-nav-bar">
        <uni-icons type="left" :size=props.iconsize @click="onNavigator"></uni-icons>
        <view class="title">{{ props.title }}</view>
        <slot name="right">&nbsp;</slot>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import {defineEmits} from 'vue'
    const props = defineProps({
        title:{
            type:String,
            default:"",
            required:true
        },
        iconsize:{
            type:Number,
            default:23,
            required:true
        }
    })
    const emit = defineEmits(['onNavigator'])
    function onNavigator()
    {
        emit('onNavigator')
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .custom-nav-bar{
        display: flex;
        align-items: center;
        justify-content: space-between;
        height: 80rpx;
        background-color: $background-black-1;
        padding: 0rpx 30rpx;
    }
</style>