<template>
    <view class="role-swipe-item">
        <uni-swipe-action>
        <uni-swipe-action-item>
		<view class="swipe-text">
			<text>{{props.role}}</text>
            <!-- <text class="role-level">{{props.level}}</text> -->
		</view>
		<template v-slot:right>
			<view class="swipe-right" @click.stop="onDelete(props.id)"><text>删除</text></view>
		</template>
	</uni-swipe-action-item>
    </uni-swipe-action>
    </view>
</template>

<script setup>
    import {ref,defineEmits} from 'vue'
    const props = defineProps({
        id:{type:Number,default:0,required:true},
        role:{type:String,default:"",required:true},
        // level:{type:String,default:"",required:true}
    })
    const emit = defineEmits(['onDeleteRole'])
    function onDelete(id)
    {
        emit('onDeleteRole',id)
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .role-swipe-item{
        height:80rpx;
        background-color: $background-black-1;
        border-bottom: 1px solid white;
		font-size: 1rem;
        .swipe-text{
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-left: 30rpx;
            margin-right: 100rpx;
            height:80rpx;
            .role-level{
                color:$background-black-5;
            }
        }
        .swipe-right{
            width:120rpx;
            background-color: $background-red-2;
            color:white;
            display:flex;
            align-items: center;
            justify-content: center;
			margin-right: 1rpx;
        }
    }
</style>