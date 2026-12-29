<template>
	<custom-nav-bar class="nav-bar" :title="'角色管理'" :iconsize="23"  @onNavigator="onNavigator">
        <template v-slot:right>
            <uni-icons type="plus" size="23"  @click="onAddRole"></uni-icons>
        </template>
    </custom-nav-bar>
    <view class="role">
        <role-swipe-item class="role-item" v-for="(item) in roleData" :key="item.role_id" :id=item.role_id :role=item.role @onDeleteRole="onDeleteRole" @click="onRoleInfo(item.role_id,item.role)"></role-swipe-item>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {DeteleRole,GetRoleAll} from '../../api/basedata'
    const roleData = ref([])

    onLoad(async ()=>{
        await CheckToken()
		try{
			const res = await GetRoleAll();
			if(res.data.status===0)
			{
				let roles = res.data.data[0]
				roleData.length=0;
				for(let i =0;i<roles.length;i++)
				{
        	        roleData.value.push({role_id:roles[i].role_id,role:roles[i].role_name});
				}
			}
			else
			{
				uni.showToast({
					title:res.data.msg,
					duration:3000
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
        
    })
    async function onDeleteRole(roleid)
    {
        await uni.showModal({
			title:"提示",
			content: "确定删除此角色？",
			success:async function(res)
			{
				if(res.confirm)
				{
					try
					{
						const res =await DeteleRole(roleid)
						if(res.data.status===0)
						{
							roleData.value.splice(roleData.value.findIndex(x => x.role_id === roleid),1)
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
    async function onRoleInfo(roleid,rolename)
    {
        uni.navigateTo({
			url:"../../pages/role-setting/role-setting",
			success: (res) => {
    			res.eventChannel.emit('sendData', { roleid: roleid,rolename:rolename})
  			}
		})
    }
	
	function onAddRole()
	{
		uni.navigateTo({
			url:"../../pages/role-setting/role-setting",
			success: (res) => {
    			res.eventChannel.emit('sendData', { roleid:  -99})
  			}
		})
	}

	function onNavigator()
	{
		uni.reLaunch({
			url:'../../pages/workbenches/workbenches'
		})
	}
</script>

<style lang="scss" scoped>
    .role{
		margin: 25rpx;
		.role-item:first-child{
			margin-top: 25rpx;
		}
	}
</style>