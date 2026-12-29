<template>
    <view class="publish-task">
        <view class="form">
            <view class="topic">主题</view>
            <uni-easyinput
                  class="inputControl"
                  v-model="taskData.title"
                  placeholder=""
                  color:red
                ></uni-easyinput>
        </view>
        <view class="form">
            <view class="topic">类别[{{taskData.tags.length}}]</view>
                <uni-data-checkbox class="form-checkbox" mode="button" multiple v-model="taskData.tags" :localdata="tasktag"></uni-data-checkbox>
        </view>
        <view class="form">
            <view class="topic">内容</view>
            <uni-easyinput
                  class="inputControl"
                  type="textarea"
                  autoHeight
                  clearable
                  maxlength="250"
                  v-model="taskData.content"
                  placeholder="最多250个字符"
                ></uni-easyinput>
        </view>
        
        <view class="form">
            <view class="topic">频率</view>
            <radio-group @change="radioFrequencyChange" class="radio-frequency">
                    <view>
						<radio class="radio-frequency-item" value="once" :checked="frequencyonce">一次</radio>
					</view>
					<view>
						<radio class="radio-frequency-item" value="hour" :checked="frequencyhour">每<uni-number-box :min="1" :max="23" :value="taskData.frequency" />小时</radio>
					</view>
                    <view>
						<radio class="radio-frequency-item" value="day" :checked="frequencyday">每<uni-number-box :min="1" :max="31" :value="taskData.frequency" />天</radio>
					</view>
                    <view class="Exclude">
                        <text>排除：</text>
                        <uni-data-select v-model="taskData.exclude_duringtime" :localdata="ExcludeData"></uni-data-select>
                    </view>
			</radio-group>
        </view>
        <view class="form">
            <view class="topic">执行人</view>
            <view class="form-execute">
                <radio-group @change="radioExecuteChange"  class="radio-execute">
                        <view>
			    			<radio class="radio-execute-item" value="Person" :checked=executeperson>工号</radio>
			    		</view>
                        <view>
			    			<radio class="radio-execute-item" value="Group" :checked=executegroup>群组</radio>
			    		</view>
			    </radio-group>
                <uni-easyinput
                      class="inputControl"
                      type="text"
                      v-model="taskData.execute"
                      :placeholder="executePlaceholder"
                    ></uni-easyinput>
            </view>
        </view>

        <view class="form form-time">
            <view class="topic">任务开始时间</view>
            <uni-datetime-picker class="datetime-picker" type="datetime" v-model="taskData.start_time" :clearIcon="false" />
        </view>
        <view class="form form-time">
            <view class="topic">预计完成时间</view>
            <uni-datetime-picker class="datetime-picker" type="datetime" v-model="taskData.end_time" :clearIcon="false" />
        </view>
        <view class="form  form-importance">
            <view class="topic">重要性</view>
            <uni-rate class="rate-importance" :touchable="false" :value="taskData.importance" margin="10" @change="onRateChange"/>
        </view>

        <view class="form" v-if="!ispublish">
            <button class="userBtn" type="primary"  @click="onPublish" :disabled="ispublish">发布</button>
            <view class="userBtn-bottom"></view>
        </view>
    </view>
</template>

<script setup>
    import {ref,watch} from 'vue'
    import {getCurrentInstance} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {GetTag,PublishTask,GetMainTaskById,GetDuringTime} from '../../api/basedata'
    const tasktag = ref([])
    const checkedTag= ref([])
    const executePlaceholder = ref("请输入工号")
    const frequencyonce = ref(true)
    const frequencyhour = ref(false)
    const frequencyday = ref(false)
    const executeperson = ref(true)
    const executegroup = ref(false)
    const taskData = ref({
        title:"",
        tags:[],
        content:"",
        create_emp:uni.getStorageSync('userId'),
        start_time:"",
        end_time:"",
        importance:0,
        up_task_id:0,
        frequency_type:"once",
        frequency:1,
        execute_type:"Person",
        execute:"",
        exclude_duringtime:0
    })
    const ispublish = ref(false);

    const ExcludeData = ref([
        // {"value": 1,"text": "8:00到20:00","disable": false},
    ])
     

    watch(taskData.value,(newVal,oldVal)=>{
      newVal.frequency_type==="once"?frequencyonce.value=true:frequencyonce.value=false
      newVal.frequency_type==="hour"?frequencyhour.value=true:frequencyhour.value=false
      newVal.frequency_type==="day"?frequencyday.value=true:frequencyday.value=false

      newVal.execute_type==="Person"?executeperson.value=true:executeperson.value=false
      newVal.execute_type==="Group"?executegroup.value=true:executegroup.value=false
    })

    const instance = getCurrentInstance()
    onLoad(async ()=>{
        await CheckToken()

        const res = await GetTag()
        if(res.data.status===0)
        {
            res.data.data[0].map((e)=>{
                tasktag.value.push({text:e.tag_item,value:e.tag_id})
            })
        }
        const timeRes = await GetDuringTime()
        if(timeRes.data.status===0)
        {
            timeRes.data.data[0].map((e)=>{
                ExcludeData.value.push({value:e.time_id,text:e.description,disable:false})
            })
        }

        try{
            const channel = instance.proxy.getOpenerEventChannel()
            channel.on('sendData',async data=>{
                if(data.up_task_id!==0 || data.up_task_id!==undefined)    //派生任务跳转的协助任务
                {
                    taskData.value.up_task_id = data.up_task_id
                    taskData.value.title = data.title
                    taskData.value.content = data.content
                }

                if(data.main_task_id!==0 || data.main_task_id!==undefined)
                {
                    const resTask = await GetMainTaskById(data.main_task_id)
                    if(resTask.data.status ===0)
                    {
                        taskData.value.title = resTask.data.data[0].title
                        taskData.value.tags = resTask.data.data[0].tags
                        taskData.value.content = resTask.data.data[0].content
                        taskData.value.start_time = resTask.data.data[0].start_time
                        taskData.value.end_time = resTask.data.data[0].end_time
                        taskData.value.importance = resTask.data.data[0].importance
                        taskData.value.frequency_type = resTask.data.data[0].frequency_type
                        taskData.value.frequency = resTask.data.data[0].frequency
                        taskData.value.execute_type = resTask.data.data[0].execute_type
                        taskData.value.execute = resTask.data.data[0].execute
                        taskData.value.exclude_duringtime = resTask.data.data[0].exclude_duringtime
                        ispublish.value = true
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
            })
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
    function radioFrequencyChange(e)
    {
        taskData.value.frequency_type = e.detail.value
    }
    function radioExecuteChange(e)
    {
        taskData.value.execute_type = e.detail.value
        if(e.detail.value==="Person")
        {
            executePlaceholder.value = "请输入工号";
        }
        else if(e.detail.value==="Group")
        {
            executePlaceholder.value = "请输入群组名称";
        }
    }
    function onRateChange(e)
    {
        taskData.value.importance = e.value
    }

    async function onPublish()
    {
        if(taskData.value.title=="")
        {
            uni.showToast({
                title:"请输入任务主题",
                duration:1000
            })
            return;
        }
        if(taskData.value.content=="")
        {
            uni.showToast({
                title:"请输入任务内容",
                duration:1000
            })
            return;
        }
        if(taskData.value.execute=="")
        {
            uni.showToast({
                title:"请输入执行对象",
                duration:1000
            })
            return;
        }
        if(taskData.value.start_time=="")
        {
            uni.showToast({
                title:"请选择开始时间",
                duration:1000
            })
            return;
        }
        if(taskData.value.end_time=="")
        {
            uni.showToast({
                title:"请选择完成时间",
                duration:1000
            })
            return;
        }
        try{
            const res = await PublishTask(taskData.value)
            if(res.data.status===0)
            {
                if(taskData.value.up_task_id===0)
                {
                    taskData.value.length=0;
                    uni.reLaunch({
                        url:'../../pages/workbenches/workbenches',
                        success:function(){
                            uni.showToast({
                                title:"发布完成",
                                icon:'success',
                                duration:1000
                            })
                        }
                    })
                }
                else
                {
                    taskData.value.length=0;
                    uni.redirectTo({
                        url:'../../pages/index/index',
                        success:function(){
                            uni.showToast({
                                title:"协助任务发布完成",
                                icon:'success',
                                duration:1000
                            })
                        }
                    })
                }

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
        catch(err)
        {
            uni.showModal({
                title:"提示",
                content:err,
                showCancel:false
            })
        }
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .publish-task{
        margin: 25rpx;
        .form{
            // margin-bottom: 30rpx;
            .topic{
                margin: 20rpx;
                color: $lux-primary;
            }
            .radio-frequency{
                border: 1px solid #ddd;
                border-radius: 6rpx;
                padding: 10rpx 10rpx 10rpx 30rpx;
                .radio-frequency-item{
                    display: flex;
                    align-items: center;

                    margin-bottom: 10rpx;
                    transform: scale(0.8);
                }
                .Exclude{
                    display: flex;
                    align-items: center;
                    width: 500rpx;
                }
            }
            .radio-execute{
                display: flex;
                align-items: center;
                .radio-execute-item{
                    margin-bottom: 10rpx;
                    transform: scale(0.8);
                }
            }
            .userBtn
            {
                margin-top: 50rpx;
                margin-bottom: 10rpx;
            }
            .userBtn-bottom{
                height: 40rpx;
            }
        }
        .form-execute{
            border-radius: 6rpx;
            .radio-execute-item{
                margin-right: 20rpx;
                margin-bottom: 20rpx;
            }
        }
        .form-importance{
            .rate-importance{
                margin: 20rpx;
            }
        }
    }
</style>