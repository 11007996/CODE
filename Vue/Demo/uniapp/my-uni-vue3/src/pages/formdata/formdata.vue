<template>
  <view class="wrap" style="padding:30rpx;">
    <!-- 1.5.12 同时支持 :model 和 :modelValue，这里用 :model 官方推荐 -->
    <uni-forms ref="formRef" :model="formData" :rules="formRules" err-show-type="text">
      <uni-forms-item label="用户名" name="username">
        <uni-easyinput v-model="formData.username" placeholder="请输入用户名" />
      </uni-forms-item>
      <uni-forms-item label="手机号" name="phone">
        <uni-easyinput v-model="formData.phone" placeholder="请输入手机号" />
      </uni-forms-item>
      <uni-forms-item label="密码" name="pwd">
        <uni-easyinput v-model="formData.pwd" type="password" placeholder="请输入密码" />
      </uni-forms-item>
    </uni-forms>
    <button @click="handleSubmit" style="margin-top:30rpx">提交校验</button>
  </view>
</template>

<script setup>
import { ref, reactive } from 'vue'
const formRef = ref(null)

const formData = reactive({
  username: '',
  phone: '',
  pwd: ''
})

// ========== 【核心区别！1.5.12 必须这样写rules】 ==========
const formRules = reactive({
  username: {
    rules: [
      { required: true, errorMessage: '用户名不能为空' },
      { minLength: 2, errorMessage: '用户名至少2个字符' }
    ]
  },
  phone: {
    rules: [
      { required: true, errorMessage: '手机号不能为空' },
      { pattern: /^1[3-9]\d{9}$/, errorMessage: '手机号格式错误' }
    ]
  },
  pwd: {
    rules: [
      { required: true, errorMessage: '密码不能为空' },
      { minLength: 6, errorMessage: '密码至少6位' }
    ]
  }
})

// 1.5.12 的 validate 返回 Promise，但是捕获方式注意！
async function handleSubmit() {
  if (!formRef.value) return
  try {
    // 校验全部字段
    await formRef.value.validate()
    uni.showToast({ title: '校验通过', icon: 'success' })
    console.log('表单数据：', formData)
  } catch (err){
    console.log('校验失败', err)
    uni.showToast({ title: '请检查表单', icon: 'none' })
  }
}
</script>
