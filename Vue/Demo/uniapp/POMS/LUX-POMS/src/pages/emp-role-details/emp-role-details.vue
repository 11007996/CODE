<template>
    <view class="emp-role-details">
        <view class="titles-content" v-for="(item_a,index_a) in roleData" :key="index_a">
            <view class="title-text">{{item_a.title}}</view>
            <view class="programs" v-for="(item_b,index_b) in item_a.programs" :key="index_b">
                <text>{{item_b.name}}</text>
                <text class="level-text">{{transAuthorityLevel(item_b.level)}}</text>
            </view>
        </view>
    </view>
</template>

<script setup>
    import {ref,computed,getCurrentInstance} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {GetRoleProgram,transAuthorityLevel} from '../../api/basedata'
    
    let rawRoleid=0; //上一页面传的Roldid
    // const roleData = ref([
    //     {title:"1",programs:[
    //         {name:"线体管理",level:2},
    //         {name:"线理",level:5},
    //         {name:"线体理",level:3},
    //     ]},
    //     {title:"2",programs:[
    //         {name:"线体管理",level:2},
    //         {name:"线理",level:5},
    //     ]},
    // ])
    const roleData = ref([])

    const instance = getCurrentInstance()
    onLoad(async ()=>{
        await CheckToken()
        const channel = instance.proxy.getOpenerEventChannel()
        channel.on('sendData', data=>{
            if(data.roleid)
            {
                rawRoleid = data.roleid;
            }
        })

        const res =await GetRoleProgram(rawRoleid)
        if(res.data.status===0)
        {
            wiashProgramData(res.data.data[0],roleData)
        }
    })
    
    // function levelCN(level)
    // {
    //     if(level<=0) return "最低权限";
    //     if(level===1) return "只读";
    //     if(level===2) return "允许修改";
    //     if(level===3) return "允许删除";
    //     if(level===4) return "完全控制";
    //     if(level>=5) return "最高权限";
    // }

    //清洗数据,更新页面
    function wiashProgramData(data,showDada)
    {
        let pre_title=0;
        const len = data.length
        for(let i=0;i<len;i++)
        {
            let programtitle = data[i].program_code.split('-')[0];
            if(programtitle!==pre_title)
            {
                let program = {title:programtitle,programs:[]}
                pre_title=programtitle
                for(;i<len;i++)
                {
                    programtitle = data[i].program_code.split('-')[0];
                    if(programtitle===pre_title)
                    {
                        program.programs.push({code:data[i].program_code,name:data[i].fun_cn,level:data[i].authority_level})
                        pre_title=programtitle
                    }
                    else
                    {
                        i--;
                        break;
                    }
                }
                showDada.value.push(program)
            }
        }
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .emp-role-details{
        .titles-content{
            .title-text{
                background-color: $background-black-3;
                height: 50rpx;
                padding-left:30rpx;
            }
            .programs{
                height: 80rpx;
                padding-left:50rpx;
                background-color: $background-black-1;
                border-bottom:1rpx solid $background-black-3;

                display: flex;
                align-items: center;
                justify-content: space-between;
                height: 80rpx;
                padding-right:50rpx;
                .level-text{
                    color:$background-black-5;
                }
            }
        }
    }



</style>