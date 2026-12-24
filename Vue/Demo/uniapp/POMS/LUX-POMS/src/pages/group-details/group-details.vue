<template>
    <view class="group-details">
        <uni-nav-bar left-icon="left" :title=group_name @clickRight="onModifyGroupEmp" @clickLeft="onNavigator">
            <template v-slot:right><uni-icons class="more-filled-icons" type="more-filled" color="black" size="25"></uni-icons></template>
        </uni-nav-bar>

        <uni-grid class="empList" :column="4" :highlight="false"  :showBorder=false>
			<uni-grid-item v-for="(item) in empData" :key="item.emp_id">
                <view class="grid-item-box"  @click=onView(item.emp_id)>
				    <uni-icons type="person" size="25"></uni-icons>
                    <text style="display: block;">{{item.emp_name}}</text>
				</view>
			</uni-grid-item>
            <!-- <uni-grid-item>
				<view class="grid-item-box" @click="onAddEmp">
					<uni-icons type="plusempty" :size="30" color="#777" />
				</view>
			</uni-grid-item>
            <uni-grid-item>
				<view class="grid-item-box" @click="onDeleteEmp">
					<uni-icons type="closeempty" :size="30" color="#777" />
				</view>
			</uni-grid-item> -->
		</uni-grid>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import {getCurrentInstance} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {GetGroupById,CheckGroupUsed} from '../../api/basedata'

    const group_name = ref("")
    const group_id = ref(0)
    const empData = ref([
        // {group_id:1,emp_id:1,emp_name:"张三"},
        // {group_id:1,emp_id:1,emp_name:"张三"},
        // {group_id:1,emp_id:1,emp_name:"张三"},
        // {group_id:1,emp_id:1,emp_name:"张三"},
        // {group_id:1,emp_id:1,emp_name:"张三"},
        // {group_id:1,emp_id:1,emp_name:"张三"},
        // {group_id:1,emp_id:1,emp_name:"张三"}
    ])

    const instance = getCurrentInstance()
    onLoad(async ()=>{
        await CheckToken()
        const channel = instance.proxy.getOpenerEventChannel()
        channel.on('sendData',async data=>{
            if(data.group_name!="")
            {
                group_name.value = data.group_name;
            }
            if(data.group_id !==0)
            {
                group_id.value = data.group_id;
                const res = await GetGroupById(group_id.value)
                if(res.data.status===0)
                {
                    empData.value.length=0;
                    empData.value = res.data.data[0];
                }
            }
        })
    })

    async function onModifyGroupEmp()
    {
        const res = await CheckGroupUsed(group_id.value)
        if(res.data.status===210)
        {
            uni.showModal({
                title:"提示",
                content:res.data.msg,
                success:async function(e){
                    if(e.confirm)
                    {
                        await uni.navigateTo({
		                	url:"../../pages/group-details-modify/group-details-modify",
		                	success: (nares) => {
                                    nares.eventChannel.emit('sendData', { group_id:group_id.value,group_name:group_name.value,empData:empData.value})
  		                	}
		                })
                    }
                }
            })
        }
        else if(res.data.status==0)
        {
            uni.navigateTo({
		    	url:"../../pages/group-details-modify/group-details-modify",
		    	success: (nares) => {
                        nares.eventChannel.emit('sendData', { group_id:group_id.value,group_name:group_name.value,empData:empData.value})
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

    function onView(e)
	{
        // console.log(e)
		uni.navigateTo({
			url:"../../pages/user-details/user-details",
			success: (res) => {
    			res.eventChannel.emit('sendData', {empid:e, opentyle: 'View' })
  			}
		})
	}
    
    function onNavigator()
    {
        uni.navigateBack()
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .group-details{
        margin: 25rpx;
        .empList{
            margin-top: 25rpx;
            .grid-item-box{
                margin:5rpx;
                flex: 1;
                display: flex;
		        flex-direction: column;
		        align-items: center;
		        justify-content: center;
                background-color:$background-black-1;
                border-radius: 20rpx;
            }

        }

    }
</style>