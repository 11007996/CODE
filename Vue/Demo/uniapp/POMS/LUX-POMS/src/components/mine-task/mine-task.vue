<template>
    <view class="mine-task">
        <view class="data-summary">
            <view class="count">
                <view class="count-item">
                    <view class="title">总数</view>
                    <view class="number">{{ total }}</view>
                </view>
                <view class="count-item">
                    <view class="title">完成</view>
                    <view class="number">{{ complete }}</view>
                </view>
                <view class="count-item">
                    <view class="title">进行</view>
                    <view class="number">{{ unfinished }}</view>
                </view>
                <view class="count-item">
                    <view class="title">拒绝</view>
                    <view class="number">{{ refuse }}</view>
                </view>
            </view>
        </view>
        <view class="charts">
            <view class="condition">
            <view class="status-option">
                <view class="status-item" :class=TimeClass @click="changeTimeClass"> 时间</view>
                <view class="status-item" :class=StatusClass @click="changeStatusClass">状态</view>
                <view class="status-item" :class=ReviewClass @click="changeReviewClass">审核</view>
            </view>
            <view class="data-select">
                <uni-data-select v-model="timeValue" :localdata="timeRange" mode="underline" hideRight @change="timeChange"></uni-data-select>
            </view>
            </view>
            <view class="data-charts">
                <qiun-data-charts v-if="TimeClass=='backblue'" type="column" loadingType="0" :opts="{extra:{column:{type:'stack'}}}" :chartData="columnchartData"/>
                <qiun-data-charts v-if="StatusClass=='backblue'" type="pie" loadingType="0" :chartData="pieStatuschartData"/>
                <qiun-data-charts v-if="ReviewClass=='backblue'" type="pie" loadingType="0" :chartData="pieReviewchartData"/>
            </view>
            
        </view>
        
    </view>    
</template>

<script setup>
    import {ref} from 'vue'
    import { onLoad } from '@dcloudio/uni-app';
    import {GetMyTask} from '../../api/basedata'
    // const opts = ref({
    //     color: ['#1890FF'],
    //     padding: [15, 15, 0, 0],
    //     xAxis: { disableGrid: true },
    //     yAxis: {
    //     gridType: 'dash',
    //     dashLength: 2,
    //     showTitle: true,
    //     data: [{ title: '单位' }]
    //     },
    //     extra: { line: { type: 'curve', width: 2 } }
    // });

    // const chartData = ref({
	// 	"categories": ["2016", "2017", "2018", "2019", "2020", "2021"],
	// 	"series": [{
	// 		"name": "目标值",
	// 		"data": [35, 36, 31, 33, 13, 34]
	// 	}, {
	// 		"name": "完成量",
	// 		"data": [18, 27, 21, 24, 6, 28]
	// 	}]
	// });

    
    const columnchartData = ref(null);   //时间状态图
    const pieStatuschartData = ref(null);   //状态饼图
    const pieReviewchartData = ref(null);   //审核饼图

    
    // const chartData = ref({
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



    const timeValue = ref(182)
    const timeRange = ref([
        {"value": 365,"text": "近一年"},
        {"value": 182,"text": "近半年"},
        {"value": 30,"text": "近一月"},
        {"value": 7,"text": "近一周"}
    ])
    let conditiontype = "TimeClass"

    const total = ref(0)
    const complete = ref(0)
    const unfinished = ref(0)
    const refuse = ref(0)
    onLoad(async ()=>{
        refreshInterface()
    })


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
        else if(conditiontype === "ReviewClass")    //按审核
        {
            let pieChardata = {series:[{data:[]}]}
            rawdata.map(e=>{
                let idx = pieChardata.series[0].data.findIndex(i=>i.name==e.review)
                if(idx===-1)
                {
                    pieChardata.series[0].data.push({name:e.review,value:1})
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




    let TimeClass = ref("backblue");
    let StatusClass = ref("nobackblue");
    let ReviewClass = ref("nobackblue");
    function changeTimeClass()
    {
        if(TimeClass.value=== "backblue") return;
        TimeClass.value = "backblue";
        StatusClass.value = "nobackblue";
        ReviewClass.value = "nobackblue";
        conditiontype = "TimeClass";

        refreshInterface()
    }
    function changeStatusClass()
    {
        if(StatusClass.value=== "backblue") return;
        StatusClass.value = "backblue";
        TimeClass.value = "nobackblue";
        ReviewClass.value = "nobackblue";
        conditiontype = "StatusClass";

        refreshInterface()
    }
    function changeReviewClass()
    {
        if(ReviewClass.value=== "backblue") return;
        ReviewClass.value= "backblue";
        StatusClass.value = "nobackblue";
        TimeClass.value = "nobackblue";
        conditiontype = "ReviewClass";

        refreshInterface()
    }


    async function refreshInterface()
    {
        try
        {
            const res = await GetMyTask(uni.getStorageSync('userId'),timeValue.value);
            if(res.data.status===0 && res.data.data.length>0)
            {
                total.value = res.data.data[0].length
                complete.value = res.data.data[0].filter(x=>x.status==="完成").length
                unfinished.value = res.data.data[0].filter(x=>x.status==="进行中").length
                refuse.value = res.data.data[0].filter(x=>x.status==="拒绝").length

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
                    case 'ReviewClass':
                        pieReviewchartData.value = data;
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

    function timeChange()
    {
        refreshInterface()
    }

</script>

<style lang="scss" scoped>
@import '@/static/style/base-style.scss';
    .mine-task{
        margin: 25rpx;
        .data-summary{
            margin-top: 20rpx;
            box-shadow:1px 1px 1px 1px $shadow-black-1;
            border-radius: 10rpx;
            border: 1rpx solid $lux-primary-l;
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
                        width: 110rpx;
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