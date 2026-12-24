<template>
    <view class="task-details">
        <view class="title">
            <text class="title-text">{{ taskInfo.title }}</text>
            <!-- <text class="title-date">{{ taskInfo.end_time }}</text> -->
        </view>
        <view class="task-content">{{ taskInfo.content }}</view>
        <view class="info">
            <view class="info-item">
                <view class="info-title">完成时间:</view>
                <view class="info-contend">{{taskInfo.end_time}}</view>
            </view>
            <view class="info-item">
                <view class="info-title">发布人员:</view>
                <view class="info-contend">{{taskInfo.emp_name}}</view>
            </view>
            <view class="info-item">
                <view class="info-title">重要等级:</view>
                <view class="info-contend">
                    <uni-rate class="rate" :readonly="true" size="20" :value=taskInfo.importance />
                </view>
            </view>
            <view class="info-item">
                <view class="info-title">流程状态:</view>
                <view class="info-contend">{{taskStatus}}</view>
            </view>
        </view>
        <view class="task-complete">
            <uni-section class="uploadImg" title="上传图片" type="line">
				<uni-file-picker limit="2" sizeType="['compressed']" :image-styles="pickerStyle" fileMediatype="image"  @select="upImg" @delete="deleteImg"></uni-file-picker>
		    </uni-section>
            <uni-section title="反馈" subTitle="" type="line" padding>
			    <uni-easyinput type="textarea" v-model="feedback" placeholder="请输入内容"></uni-easyinput>
		    </uni-section>
            <view class="btn" v-if="ishowBtn">
                <view class="btn-commit" @click="onCommit">完成</view>
                <view class="btn-assist" @click="onAssist">协助</view>
                <view class="btn-refuse" @click="onRefuse">拒绝</view>
            </view>
        </view>
    </view>
</template>



<script setup>
    import {ref,reactive,computed,getCurrentInstance} from 'vue'
    import {uploadTaskImgServer,CompleteDeriveTaskNoImg,RefuseTask} from '../../api/basedata'
    import {CheckToken} from '../../api/base'
    import { onLoad } from '@dcloudio/uni-app';
    const ishowBtn = ref(true)
    const taskInfo=reactive({
            "derive_task_id":0,
            "title":"",
            "content":"",
            "end_time":"",
            "emp_name":"",
            "status":"",
            "importance":0
        })
    const pickerStyle = reactive({
        "height": "200rpx",
    	"width": "200rpx",
    	"border":{
    		"color":"#eee",		
    		"width":"1px",		
    		"style":"solid", 	
    		"radius":"10rpx"
    	}
    })
    const imagePath = ref([])
    const feedback = ref("")

    const instance = getCurrentInstance()
    onLoad(async ()=>{
        await CheckToken();
        const channel = instance.proxy.getOpenerEventChannel()
        channel.on('sendData', data=>{
            if(data.taskdata!==undefined)
            {
                taskInfo.derive_task_id = data.taskdata.derive_task_id
                taskInfo.title = data.taskdata.title
                taskInfo.content = data.taskdata.content
                taskInfo.end_time = data.taskdata.end_time
                taskInfo.emp_name = data.taskdata.emp_name
                taskInfo.importance = data.taskdata.importance
            }
        })
    })

    const taskStatus = computed(()=>{
        switch(taskInfo.status)
        {
            case "Ongoing":
                return "进行中";
                break;
            case "Complete":
                return "已完成"
                break;
            case "Refuse":
                return "拒绝执行"
                break;
            default:
                return "其它"
                break;
        }
    })

    async function onCommit()
    {
        uni.showLoading({title: '提交中'})
        if(imagePath.value.length===0)
        {
            try
            {
                const res = await CompleteDeriveTaskNoImg(taskInfo.derive_task_id,feedback.value)
                uni.hideLoading()
                if(res.data.status===0)
                {
                    uni.reLaunch({
                        url:'../../pages/index/index',
                        success:function(){
                         uni.showToast({
                             title:"完成",
                             icon:'success',
                             duration:1000,
                         })
                        }
                    })
                }
                else
                {
                    uni.showModal({
                        title:"提示",
                        content:err,
                        showCancel:false
                    })
                    return;
                }
            }
            catch(err)
            {
                uni.hideLoading()
                uni.showModal({
                    title:"提示",
                    content:err,
                    showCancel:false
                })
            }
        }
        else
        {
            let objImg = [];
            imagePath.value.map((e)=>{
                objImg.push({
                    url: '/api/BasicData/uploadTaskImgServer',
                    name: 'TaskImg', // 必须与 C# WebAPI 中 IFormFile 的参数名一致
                    filePath: e, // 本地临时文件路径
                    formData: {
                      // 如果后端还需要其他参数，可以放在这里
                      derive_task_id: taskInfo.derive_task_id,
                      feedback:feedback.value
                    },
                    success(res){
                        // console.log(res)
                    },
                    fail(res){
                        // console.log(res)
                    }
                })
            })
            try
            {
                objImg.map(async (obj)=>{
                        const res =await uploadTaskImgServer(obj)
                        uni.hideLoading()
                        if(res.data.status===0)
                        {
                            uni.showToast({
                                title:"完成",
                                icon:'success',
                                duration:1000,
                                success:function(){
                                    uni.reLaunch({
                                        url:'../../pages/index/index'
                                    })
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
                            return;
                        }
                    })
                }
            catch(err)
            {
                uni.hideLoading()
                uni.showModal({
                    title:"提示",
                    content:err,
                    showCancel:false
                })
            }
        }
        
    }

    function onAssist()
    {
        uni.navigateTo({
            url:"../../pages/publish-task/publish-task",
            success: (res) => {
    			res.eventChannel.emit('sendData', { up_task_id:taskInfo.derive_task_id,title:taskInfo.title,content:taskInfo.content})
  			}
        })
    }

    async function onRefuse()
    {
        try
        {
            const res = await RefuseTask(taskInfo.derive_task_id,feedback.value)
            if(res.data.status===0)
            {
                uni.reLaunch({
                    url:'../../pages/index/index',
                    success:function(){
                     uni.showToast({
                         title:"拒绝OK",
                         icon:'success',
                         duration:1000
                     })
                    }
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
    }

    function upImg(e)
    {
        e.tempFilePaths.map((path)=>{
            imagePath.value.push(path)
        })
    }
    function deleteImg(e)
    {
        imagePath.value.splice(imagePath.value.findIndex(x=>x==e.tempFilePath),1);
    }
</script>

<style lang="scss" scoped>
@import '../../static/style/base-style.scss';
    .task-details{
        margin:0rpx 25rpx 0rpx 25rpx;
        .title{
            // margin-top: 30rpx;
            margin-bottom: 20rpx;
            // background-color: $background-black-1;
            border-bottom: 2rpx solid $lux-primary-l;
            display:flex;
            align-items: end;
            justify-content: space-between;
            .title-text{
                font-size: 50rpx;
                padding:20rpx 25rpx 0rpx 25rpx;
                color:$lux-primary-l;
            }
            .title-date{
                font-size: 50rpx;
                padding:20rpx 25rpx 5rpx 25rpx;
                font-size:30rpx;
                color: gray;
            }
        }
        .task-content{
            white-space: pre-line;
            max-height: 400rpx;
            min-height: 200rpx;
            padding:25rpx;
            // border: 1rpx solid $lux-primary-l;
            border-radius: 10rpx;
            background-color: $background-black-1;
            box-shadow: 0px 0px 0px 1px $shadow-black-1;

        }
        .info{
            margin-top: 20rpx;
            .info-item{
                display:flex;
                align-items: center;
                height:70rpx;
                margin-left:30rpx;
                .info-title{
                    margin-right: 30rpx;
                    
                }
            }
        }
        .task-complete{
            .uploadImg{
                margin-top: 20rpx;
            }

            .btn{
                display: flex;
                align-items: center;
                justify-content: space-around;
                .btn-commit{
                margin:10rpx 10rpx 10rpx 20rpx;
                display:flex;
                justify-content: center;
                align-items: center;
                background-color: $lux-primary;
                height: 80rpx;
                border-radius: 10rpx;
                color:white;
                width: 33%;
                }
                .btn-assist{
                    margin:10rpx 10rpx 10rpx 10rpx;
                    display:flex;
                    justify-content: center;
                    align-items: center;
                    background-color: $lux-primary-d;
                    height: 80rpx;
                    border-radius: 10rpx;
                    color:white;
                    width: 33%;
                }
                .btn-refuse{
                    margin:10rpx 20rpx 10rpx 10rpx;
                    display:flex;
                    justify-content: center;
                    align-items: center;
                    background-color: $background-red-2;
                    height: 80rpx;
                    border-radius: 10rpx;
                    color:white;
                    width: 33%;
                }
            }
            
            
        }
    }
</style>