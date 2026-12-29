<template>
    <view class="mine-publish">
        <view class="data-summary">
            <view class="count">
                <view class="count-item">
                    <view class="title">总数</view>
                    <view class="number">{{ total }}</view>
                </view>
                <view class="count-item">
                    <view class="title">创建</view>
                    <view class="number">{{ create }}</view>
                </view>
                <view class="count-item">
                    <view class="title">进行</view>
                    <view class="number">{{ ongoing }}</view>
                </view>
                <view class="count-item">
                    <view class="title">完成</view>
                    <view class="number">{{ complete }}</view>
                </view>
                <view class="count-item">
                    <view class="title">暂停</view>
                    <view class="number">{{ suapend }}</view>
                </view>
                <view class="count-item">
                    <view class="title">终止</view>
                    <view class="number">{{ end }}</view>
                </view>
            </view>
        </view>
        <view class="charts">
            <view class="condition">
            <view class="status-option">
                <view class="status-item" :class=TimeClass @click="changeTimeClass"> 时间</view>
                <view class="status-item" :class=StatusClass @click="changeStatusClass">状态</view>
                <view class="status-item" :class=ImportanceClass @click="changeImportanceClass">重要性</view>
            </view>
            <view class="data-select">
                <uni-data-select v-model="timeValue" :localdata="timeRange" mode="underline" hideRight @change="timeChange"></uni-data-select>
            </view>
            </view>
            <view class="data-charts">
                <qiun-data-charts v-if="TimeClass=='backblue'" type="column" loadingType="0" :opts="{extra:{column:{type:'stack'}}}" :chartData="columnchartData"/>
                <qiun-data-charts v-if="StatusClass=='backblue'" type="pie" loadingType="0" :chartData="pieStatuschartData"/>
                <qiun-data-charts v-if="ImportanceClass=='backblue'" type="pie" loadingType="0" :chartData="pieImportancechartData"/>
            </view>
            
        </view>
        
    </view>    
</template>

<script setup>
    import {ref} from 'vue'
    import { onLoad } from '@dcloudio/uni-app';
    import {GetMyPublish} from '../../api/basedata'
    const timeValue = ref(182)
    const timeRange = ref([
        {"value": 365,"text": "近一年"},
        {"value": 182,"text": "近半年"},
        {"value": 30,"text": "近一月"},
        {"value": 7,"text": "近一周"}
    ])
    let conditiontype = "TimeClass"
    const total = ref(0)
    const create = ref(0)
    const ongoing = ref(0)
    const complete = ref(0)
    const suapend = ref(0)
    const end = ref(0)

    const columnchartData = ref(null);   //时间状态图
    const pieStatuschartData = ref(null);   //状态饼图
    const pieImportancechartData = ref(null);   //重要性饼图

    // const pieImportancechartData = ref({
    //     series: [
    //       {
    //         data: [
    //             {"name":"一班","value":50,"labelText":"一班:50人"},
    //             {"name":"二班","value":30,"labelText":"二班:18人"},
    //             {"name":"三班","value":20,"labelText":"三班:18人"},
    //             {"name":"四班","value":18,"labelText":"四班:18人"},
    //             {"name":"五班","value":8,"labelText":"五班:18人"}]
    //       }
    //     ]
    // });



    let TimeClass = ref("backblue");
    let StatusClass = ref("nobackblue");
    let ImportanceClass = ref("nobackblue");

    onLoad(async ()=>{
        refreshInterface()
    })

    async function refreshInterface()
    {
        try
        {
            const res = await GetMyPublish(uni.getStorageSync('userId'),timeValue.value);
            if(res.data.status===0 && res.data.data.length>0)
            {
                total.value = res.data.data[0].length
                create.value = res.data.data[0].filter(x=>x.status==="创建").length
                ongoing.value = res.data.data[0].filter(x=>x.status==="进行").length
                complete.value = res.data.data[0].filter(x=>x.status==="完成").length
                suapend.value = res.data.data[0].filter(x=>x.status==="暂停").length
                end.value = res.data.data[0].filter(x=>x.status==="终止").length

                // // let columnChardata = [{time:12,num:20},{time:10,num:20}]
                let data = washdata(res.data.data[0])
                switch (conditiontype)
                {
                    case 'TimeClass':
                        columnchartData.value = data;
                        break;
                    case 'StatusClass':
                        pieStatuschartData.value = data;
                        break;
                    case 'ImportanceClass':
                        pieImportancechartData.value = data;
                        console.log(pieImportancechartData.value)
                        break;
                }
            }
            else if(res.data.status===0)
            {
                return;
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

    function washdata(rawdata)
    {
        if(conditiontype === "TimeClass")   //按时间
        {
            let columnChardata = []
            if(timeValue.value===365 || timeValue.value===182)
            {
                rawdata.map(e=>{
                    let idx = columnChardata.findIndex(i=>i.time==e.mm && i.status==e.status)
                    if(idx===-1)
                    {
                        columnChardata.push({time:e.mm,status:e.status,num:1})
                    }
                    else
                    {
                        columnChardata[idx].num = columnChardata[idx].num + 1
                    }
                })
            }
            else if(timeValue.value===30)
            {
                rawdata.map(e=>{
                    let idx = columnChardata.findIndex(i=>i.time==e.ww && i.status==e.status)
                    if(idx===-1)
                    {
                        columnChardata.push({time:e.ww,status:e.status,num:1})
                    }
                    else
                    {
                        columnChardata[idx].num = columnChardata[idx].num + 1
                    }
                })
            }
            else if(timeValue.value===7)
            {
                rawdata.map(e=>{
                    let idx = columnChardata.findIndex(i=>i.time==e.dd && i.status==e.status)
                    if(idx===-1)
                    {
                        columnChardata.push({time:e.dd,status:e.status,num:1})
                    }
                    else
                    {
                        columnChardata[idx].num = columnChardata[idx].num + 1
                    }
                })
            }
            

            // let chartData = {categories:[],series:[{name:"月份",data:[]}]};
            let chartDataRe = {categories:[],series:[]};

            columnChardata.sort((a, b) =>{
                if (a.time === b.time) {
                    return a.status.localeCompare(b.status);
                }
                return a.time - b.time;
            });

            columnChardata.map(x=>{
                if(chartDataRe.categories.findIndex(i=>i===x.time)<0)
                {
                    chartDataRe.categories.push(x.time)
                }
            })

            columnChardata.map(x=>{
                if(chartDataRe.series.findIndex(i=>i.name==x.status)<0)
                {
                    chartDataRe.series.push({name:x.status,data:[]})
                    chartDataRe.series[chartDataRe.series.length-1].data.length = chartDataRe.categories.length
                    chartDataRe.series[chartDataRe.series.length-1].data.fill(0)
                }
                let idxtime = chartDataRe.categories.findIndex(i=>i==x.time)
                let idxStatus = chartDataRe.series.findIndex(i=>i.name==x.status);
                chartDataRe.series[idxStatus].data[idxtime]=x.num
            })
            return chartDataRe;
        }
        else if(conditiontype === "StatusClass")    //按状态
        {
            let pieChardata = {series:[{data:[]}]}
            rawdata.map(e=>{
                let idx = pieChardata.series[0].data.findIndex(i=>i.name==e.status)
                if(idx===-1)
                {
                    pieChardata.series[0].data.push({name:e.status,value:1})
                }
                else
                {
                    pieChardata.series[0].data[idx].value = pieChardata.series[0].data[idx].value + 1
                }
            })
            pieChardata.series[0].data.map(x=>{
                x.labelText = x.name + ":"+ x.value;
            })
            return pieChardata;
        }
        else if(conditiontype === "ImportanceClass")    //按重要性
        {
            let pieChardata = {series:[{data:[]}]}
            rawdata.map(e=>{
                let idx = pieChardata.series[0].data.findIndex(i=>i.name==e.importance)
                if(idx===-1)
                {
                    pieChardata.series[0].data.push({name:e.importance,value:1})
                }
                else
                {
                    pieChardata.series[0].data[idx].value = pieChardata.series[0].data[idx].value + 1
                }
            })
            pieChardata.series[0].data.map(x=>{
                x.labelText = x.name + ":"+ x.value;
            })
            return pieChardata;
        }
    }


    function changeTimeClass()
    {
        if(TimeClass.value=== "backblue") return;
        TimeClass.value = "backblue";
        StatusClass.value = "nobackblue";
        ImportanceClass.value = "nobackblue";
        conditiontype = "TimeClass";

        refreshInterface()
    }
    function changeStatusClass()
    {
        if(StatusClass.value=== "backblue") return;
        StatusClass.value = "backblue";
        TimeClass.value = "nobackblue";
        ImportanceClass.value = "nobackblue";
        conditiontype = "StatusClass";

        refreshInterface()
    }
    function changeImportanceClass()
    {
        if(ImportanceClass.value=== "backblue") return;
        ImportanceClass.value= "backblue";
        StatusClass.value = "nobackblue";
        TimeClass.value = "nobackblue";
        conditiontype = "ImportanceClass";

        refreshInterface()
    }
    function timeChange()
    {
        refreshInterface()
    }
</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .mine-publish{
        margin: 25rpx;
        .data-summary{
            margin-top: 20rpx;
            box-shadow:1px 1px 1px 1px $shadow-black-1;
            border-radius: 10rpx;
            border: 1rpx solid $lux-primary-l;
            // background-color: $background-black-5;
            .count{
                display: flex;
                align-items: center;
                justify-content: space-between;
                .count-item{
                    display: flex;
                    flex-direction: column;
                    align-items: center;
                    justify-content: center;
                    padding: 30rpx;
                    .title{
                        font-size: 40rpx;
                        margin-bottom: 20rpx;
                        color:$lux-primary-l;
                    }
                    .number{
                        font-size: 35rpx;
                        color:#F56C6C;
                    }
                }
            }
        }
        .charts{
            .condition{
                display: flex;
                align-items: center;
                justify-content: space-between;
                .status-option{
                    margin-top: 30rpx;
                    display:inline-flex;
                    .status-item{
                        display:flex;
                        align-items: center;
                        justify-content: center;
                        background-color: $background-black-1;
                        margin-left: 10rpx;
                        width: 130rpx;
                        height:60rpx;
                        border-radius: 30rpx;
                    }
                    .backblue{
                        background-color: $lux-primary-ll;
                    }
                    .nobackblue{
                        background-color: $background-black-1;
                    }
                    .status-item:hover{
                        background-color: $lux-primary-ll;
                    }
                }
                .data-select{
                    margin-top: 30rpx;
                    width:130rpx;
                }
            }
            .data-charts{
                margin-top: 50rpx;
            }
        }
    }
</style>