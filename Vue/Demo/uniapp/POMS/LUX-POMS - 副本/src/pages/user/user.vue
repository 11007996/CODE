<template>
    <view class="user">
        <uni-nav-bar left-icon="left" right-icon="plus" title="用户管理" @clickRight="onAddUser" @clickLeft="onNavigator"/>

        <view class="query-tab">
            <uni-data-select class="querycondition" v-model="condition" :localdata="queryitem" hideRight="true" mode="none" @change="change"></uni-data-select>
            <input class="queryinput" focus v-model="conditionData" />
            <view class="query-btn" @click="onGetUsersAll(condition,conditionData)">
                <uni-icons type="search" color="white" size="30"></uni-icons>
            </view>
        </view>

        <uni-table class="user-table" border stripe emptyText="暂无更多数据" >
	        <uni-tr class="user-tr">
	        	<uni-th width="200rpx" class="user-th user-empno" align="center">工号</uni-th>
	        	<uni-th width="200rpx" class="user-th user-empname" align="center">姓名</uni-th>
	        	<uni-th width="200rpx" class="user-th user-empdepart" align="center">部门</uni-th>
	        	<uni-th width="100rpx" class="user-th user-modify" align="center" v-if="authority>2">修改</uni-th>
	        	<uni-th width="100rpx" class="user-th user-delete" align="center"  v-if="authority>3">删除</uni-th>
	        </uni-tr>
	        <uni-tr class="user-tr" v-for="(item,index) in userData" :key=item.emp_id>
	        	<uni-td class="user-th user-underline" align="center" @click="onView(item.emp_id)">
					{{item.emp_no}}
				</uni-td>
	        	<uni-td class="line-th" align="center">{{item.emp_name}}</uni-td>
	        	<uni-td class="line-th" align="center">{{item.depart_code}}</uni-td>
	        	<uni-td class="line-th" align="center" v-if="authority>2"><uni-icons type="gear" size="20" @click="onModify(item.emp_id)"></uni-icons></uni-td>
	        	<uni-td class="line-th" align="center" v-if="authority>3"><uni-icons type="trash" size="20" @click="onDelete(item.emp_id,index)"></uni-icons></uni-td>
	        </uni-tr>
        </uni-table>
    </view> 
</template>

<script setup>
import {ref,reactive} from 'vue'
import {GetUsersAll,DeleteUser,GetMenuAuthority} from '../../api/basedata'
import {CheckToken} from '../../api/base'
import {onLoad} from '@dcloudio/uni-app'
    const authority = ref(0);
    const queryitem = reactive([
        {"value": "empno","text": "工号","disable": false},
        {"value": "empname","text": "姓名","disable": false},
        {"value": "enabled","text": "有效","disable": false}
    ]);
    const condition= ref("empno");
    const conditionData= ref(null);
    const userData = ref([])
    
    onLoad(async ()=>{
		await CheckToken();
		const resAuthority = await GetMenuAuthority(uni.getStorageSync('userId'),'line')
		if(resAuthority.data.status===0)
		{
			authority.value = resAuthority.data.data[0];
		}
		else
		{
			return;
		}
        const res =await GetUsersAll(condition,conditionData);
        if(res.data.status===0)
        {
            userData.value = res.data.data[0];
        }
        else
        {
            userData.value=null;
        }
    })
    async function onGetUsersAll(condition,conditionData)
    {
        const res =await GetUsersAll(condition,conditionData);
        if(res.data.status===0)
        {
            userData.value = res.data.data[0];
        }
        else
        {
            userData.value=null;
        }
    }

    function onNavigator()
    {
        uni.reLaunch({
            url:'../../pages/workbenches/workbenches'
        })
    }
    function onAddUser()
	{
		uni.navigateTo({
			url:"../../pages/user-details/user-details",
			success: (res) => {
    			res.eventChannel.emit('sendData', { opentyle: 'Add' })
  			}
		})
	}
	function onView(e)
	{
		uni.navigateTo({
			url:"../../pages/user-details/user-details",
			success: (res) => {
    			res.eventChannel.emit('sendData', {empid:e, opentyle: 'View' })
  			}
		})
	}
    function onModify(e)
    {
        uni.navigateTo({
			url:"../../pages/user-details/user-details",
			success: (res) => {
    			res.eventChannel.emit('sendData', {empid:e, opentyle: 'Modify' })
  			},
			fail(err){
				uni.showToast({
					title: err,
                    icon:'none',
	                duration: 3000
				})
			}
		})
    }
    async function onDelete(userid,index)
	{
		await uni.showModal({
			title:"提示",
			content: "确定删除此员工？",
			success:async function(res)
			{
				if(res.confirm)
				{
					try
					{
						const res =await DeleteUser(userid)
						if(res.data.status===0)
						{
							userData.value.splice(index, 1);
						}
						else
						{
							uni.showModal({
								title:"错误",
								content: res.data.msg
							})
						}
					}
					catch(err)
					{
						uni.showModal({
							title:"错误",
							content: err
						})
					}
				}
			}
		})
	}
</script>


<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .user{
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
        .user-table{
            margin-top: 10rpx;
            .user-tr{
				.user-th.user-name{
					max-width: 250rpx;
				}
				.user-th.user-alias{
					max-width: 250rpx;
				}
				.user-th.user-desc{
					max-width: 250rpx;
				}
				.user-th.user-modify,.user-th.user-delete{
					max-width: 100rpx;
				}
				.user-th.user-underline
				{
					text-decoration: underline;
					color: $lux-primary;
				}
            }
        }
    }
</style>