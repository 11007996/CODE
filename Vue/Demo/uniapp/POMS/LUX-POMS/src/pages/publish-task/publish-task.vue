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
						<radio class="radio-frequency-item" value="once" :checked="true">一次</radio>
					</view>
					<view>
						<radio class="radio-frequency-item" value="hour" :checked="false">每<uni-number-box :min="1" :max="23" :value="taskData.frequency" />小时</radio>
					</view>
                    <view>
						<radio class="radio-frequency-item" value="day" :checked="false">每<uni-number-box :min="1" :max="31" :value="taskData.frequency" />天</radio>
					</view>
			</radio-group>
        </view>
        <view class="form">
            <view class="topic">执行人</view>
            <view class="form-execute">
                <radio-group @change="radioExecuteChange"  class="radio-execute">
                        <view>
			    			<radio class="radio-execute-item" value="Person" :checked="true">工号</radio>
			    		</view>
                        <view>
			    			<radio class="radio-execute-item" value="Group" :checked="false">群组</radio>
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

        <view class="form">
            <button class="userBtn" type="primary"  @click="onPublish">发布</button>
            <!-- <button v-if="!onlyRead" class="userBtn" @click="onCancel">取消</button> -->
        </view>
    </view>
</template>

<script setup>
    import {ref} from 'vue'
    import {onLoad} from '@dcloudio/uni-app'
    import {CheckToken} from '../../api/base'
    import {GetTag,PublishTask} from '../../api/basedata'
    const tasktag = ref([])
    const checkedTag= ref([])
    const executePlaceholder = ref("请输入工号")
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
        execute:""
    })
    
    onLoad(async ()=>{
        await CheckToken()
        const res = await GetTag()
        if(res.data.status===0)
        {
            res.data.data[0].map((e)=>{
                tasktag.value.push({text:e.tag_item,value:e.tag_id})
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
        const res = await PublishTask(taskData.value)
        if(res.data.status===0)
        {
            taskData.value.length=0;
        }
        else
        {
            console.log(res)
        }
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .publish-task{
        margin: 25rpx;
        .form{
            margin-bottom: 10rpx;
            .topic{
                margin: 20rpx;
                color: $lux-primary;
            }
            .radio-frequency{
                border: 1px solid #ddd;
                border-radius: 6rpx;
                padding: 10rpx;
                padding: 10rpx 10rpx 10rpx 20rpx;
                .radio-frequency-item{
                    display: flex;
                    align-items: center;

                    margin-bottom: 10rpx;
                    transform: scale(0.8);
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