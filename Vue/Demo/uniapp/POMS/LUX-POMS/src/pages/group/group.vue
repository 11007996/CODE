<template>
    <view class="group">
        <uni-nav-bar left-icon="left" right-icon="plus" title="群组" @clickRight="onAddRole" @clickLeft="onNavigator"/>
        <view class="query-tab">
            <uni-data-select class="querycondition" v-model="condition" :localdata="queryitem" hideRight="true" mode="none"></uni-data-select>
            <input class="queryinput" focus v-model="conditionData" @blur="onGetGroup(condition,conditionData)"/>
            <view class="query-btn" @click="onGetGroup(condition,conditionData)">
                <uni-icons type="search" color="white" size="30"></uni-icons>
            </view>
        </view>
        <view class="groupView">
            <view class="group-item" v-for="(item) in groupData" :key="item.group_id">
                <text class="group-text">{{ item.group_name }}</text>
                <uni-icons type="right" size="25" color="#ccc"></uni-icons>
            </view>

        </view>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import { onLoad } from '@dcloudio/uni-app'
    import {GetGroups} from '../../api/basedata'

    const queryitem = ref([
        {"value": "group_name","text": "群组名称","disable": false}
    ])
    const condition = ref("group_name")

    const groupData=ref([])

    onLoad(async ()=>{
        const res = await GetGroups()
        if(res.data.status===0)
        {
            res.data.data[0].map((e)=>{
                groupData.value.push({"group_id":e.group_id,"group_name":e.group_name})
            })
        }
        else
        {
            uni.showToast({
                title:res.data.msg,
                icon:'fail',
                duration:1000
            })
        }
    })

    function onGetGroup(condition,conditionData)
    {
        
    }

    function onNavigator()
    {
        uni.navigateBack()
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .group{
        margin:25rpx;
        .query-tab{
            border:1px solid $lux-primary-l;
            border-radius: 10rpx;
            // overflow: hidden;
            display: flex;
            align-items: center;
            justify-content: center;
            width: 100%;
            height:70rpx;
            .querycondition{
                border:none;
            }
            .queryinput{
                height:100%;
            }
            .query-btn{
                background:$lux-primary-l;
                height:70rpx;
                width:100rpx;
                display: flex;
                align-items: center;
                justify-content: center;
                color:$background-black-1;
                border-radius:0rpx 10rpx 10rpx 0rpx;
            }
        }
        .groupView{
            margin-top: 20rpx;
            border-radius: 10rpx;
            overflow: hidden;
            .group-item{
                display: flex;
                align-items: center;
                justify-content: space-between;
                padding-left: 30rpx;
                padding-right: 20rpx;
                background-color: $background-black-1;
                height: 80rpx;
                border-bottom: 2rpx solid $background-black-3;
                .group-text{
                    font-size:30rpx;
                }
            }
            .group-item:last-child{
                border-bottom:none;
            }
        }
    }
    
</style>