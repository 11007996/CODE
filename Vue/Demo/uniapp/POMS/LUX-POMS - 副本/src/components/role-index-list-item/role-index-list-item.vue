<template>
    <view class="role-index-list-item">
        <uni-swipe-action>
            <uni-swipe-action-item>
	        	<view class="swipe-item">
	        		<text>{{props.program.name}}</text>
                    <text v-if="props.program.level!==0 || props.program.useed" class="level-text">{{transAuthorityLevel(props.program.level)}}</text>
	        	</view>
	        	<template v-slot:right>
	        		<view v-if="props.program.useed" class="swipe-right" @click="onDelete(props.program.code)"><text>移除</text></view>
	        		<view v-else class="swipe-right">
                        <!-- <text>添加</text> -->
                         <picker @change="(e) => bindPickerChange(e, props.program.code)" :value="Levelindex" :range="roleLevelCN">
						    <text>添加</text>
					    </picker>
                    </view>
	        	</template>
	        </uni-swipe-action-item>
        </uni-swipe-action>
    </view>
</template>

<script setup>
    import {ref,computed,defineEmits} from 'vue'
    import {transAuthorityLevel} from '../../api/basedata'
    const props = defineProps({
        program:{type: Object,default:{}}
    })


    const roleLevelCN =["最低权限","只读","允许修改","允许删除","完全控制","最高权限"]
    const Levelindex = ref(0);
    // {code:"1-2-5",name:"线体理",level:3,useed:true}
    const emit = defineEmits(['upModifyDataItem'])
    function bindPickerChange(e,code)
    {
        let modifyData = {code:code,name:props.program.name,level:e.detail.value,useed:!props.program.useed}
        emit('upModifyDataItem',modifyData)
    }
    
    function onDelete(code)
    {
        let modifyData = {code:code,name:props.program.name,level:0,useed:!props.program.useed}
        emit('upModifyDataItem',modifyData)
    }
    
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .role-index-list-item{
        height: 80rpx;
        padding-left:50rpx;
        background-color: $background-black-1;
        border-bottom:1rpx solid $background-black-3;
        .swipe-item{
            display: flex;
            align-items: center;
            justify-content: space-between;
            height: 80rpx;
            padding-right:50rpx;
            .level-text{
                color:$background-black-5;
            }
        }
        .swipe-right{
            margin-left: 2rpx;
            width:120rpx;
            display:flex;
            align-items: center;
            justify-content: center;
            background-color: $background-red-2;
            color:white
        }
    }
    .role-index-list-item:last-child{
        border-bottom:none;
    }
    
</style>