<template>
    <custom-nav-bar class="nav-bar" :title=group_name :iconsize="23"  @onNavigator="onNavigator">
        <template v-slot:right>
            <uni-icons type="more-filled" size="23"  @click="onModifyGroupEmp"></uni-icons>
        </template>
    </custom-nav-bar>
    <view class="group-details">
        <uni-grid class="empList" :column="4" :highlight="false"  :showBorder=false>
			<uni-grid-item v-for="(item) in empData" :key="item.emp_id">
                <view class="grid-item-box"  @click=onView(item.emp_id)>
				    <uni-icons type="person" size="25"></uni-icons>
                    <text style="display: block;">{{item.emp_name}}</text>
				</view>
			</uni-grid-item>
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
                else{
                    uni.showModal({
                        title:'提示',
                        content:uni.data.msg,
                        showCancel:false
                    })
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
		uni.navigateTo({
			url:"../../pages/user-details/user-details?empid="+e+"&opentyle=View"
			// success: (res) => {
   //  			res.eventChannel.emit('sendData', {empid:e, opentyle: 'View' })
  	// 		}
		})
	}
    
    function onNavigator()
    {
        // uni.navigateBack()
        uni.navigateTo({
			url:"../../pages/group/group",
		})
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