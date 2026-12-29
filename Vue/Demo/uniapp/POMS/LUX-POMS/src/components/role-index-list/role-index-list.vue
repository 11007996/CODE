<template>
    <view class="role-index-list">
        <view class="text-title">{{ props.title }}</view>
        <!-- <role-index-list-item></role-index-list-item> -->
        <role-index-list-item v-for="(item,index) in programs" :key="index" :program="item" @upModifyDataItem="upModifyDataList"></role-index-list-item>
    </view>
</template>

<script setup>
    import {ref,defineEmits} from 'vue'
    const props = defineProps({
        title:{type:String,default:"drhtrh",required:true},
        programs: {type: Array,default: () => []}
    })
    // const programss  = ref([
    //         {code:"1-2-3",name:"线体管理",level:2,useed:true},
    //         {code:"1-2-4",name:"线理",level:5,useed:true},
    //         {code:"1-2-5",name:"线体理",level:3,useed:true},
    //     ])
    const emit = defineEmits(['upModifyData'])
    function upModifyDataList(modifyData)
    {
        emit('upModifyData',modifyData)
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .role-index-list{
        .text-title{
            background-color: $background-black-3;
            height: 40rpx;
            padding-left:30rpx;
			display: flex;
			align-items: center;
        }
    }
</style>