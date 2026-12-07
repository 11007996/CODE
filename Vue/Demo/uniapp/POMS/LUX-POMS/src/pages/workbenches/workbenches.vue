<template>
    <view class="workbenches">
        <!-- 菜单区域 -->
        <view class="menu-container">
            <MultiCollapse 
                :menuData="menuData"
                @item-click="onMenuClick"
            />
        </view>
    </view>
</template>

<script setup>
import { ref, reactive, computed } from 'vue'
import {GetMenu} from '../../api/basedata'
import {onLoad} from '@dcloudio/uni-app'
onLoad(async ()=>{
    const res = await GetMenu(uni.getStorageSync("userId"));
    if(res.data.status===0)
    {
        menuData.value = washMenuData(res.data.data[0]);
    }
    else
    {
        uni.showModal({
            title:"提示",
            content:res.data.msg,
            showCancel:false
        })
    }
})





function washMenuData(rawMenus) {
    // 判断输入格式：对象数组 vs 二维数组
    const isObjectArray = rawMenus[0] && typeof rawMenus[0] === 'object' && !Array.isArray(rawMenus[0])
    
    // 统一转换为对象数组格式
    const items = rawMenus.map(item => {
        if (isObjectArray) {
            // {id, title, page_name}
            return {
                id: item.id,
                title: item.title,
                page_name: item.page_name || ''
            }
        } else {
            // ["id", "title", "page_name"]
            return {
                id: item[0],
                title: item[1],
                page_name: item[2] || ''
            }
        }
    })

    // 按 ID 排序（确保父节点在子节点前面）
    items.sort((a, b) => a.id.localeCompare(b.id))

    const nodeMap = new Map()
    const rootNodes = []

    // 第一遍：创建所有节点
    items.forEach(item => {
        const node = {
            id: item.id,
            title: item.title,
            open: false
        }
        
        if (item.page_name) {
            node.page_name = item.page_name
        }
        
        nodeMap.set(item.id, node)
    })

    // 第二遍：建立父子关系
    items.forEach(item => {
        const currentNode = nodeMap.get(item.id)
        const idParts = item.id.split('-')
        
        if (idParts.length > 1) {
            // 有父节点
            const parentId = idParts.slice(0, -1).join('-')
            const parentNode = nodeMap.get(parentId)
            
            if (parentNode) {
                // 父节点添加 children
                if (!parentNode.children) {
                    parentNode.children = []
                }
                parentNode.children.push(currentNode)
            } else {
                // 父节点不存在，作为根节点
                rootNodes.push(currentNode)
            }
        } else {
            // 顶级节点
            rootNodes.push(currentNode)
        }
    })
    return rootNodes
}

const menuData= ref([]);
// const menuD= ref([["1","系统管理",""],["1-1","系统资料",""],["1-1-1","线别","line"],["1-1-2","部门","department"],
// ["1-2","仓库管理",""],["1-2-1","仓位管理","ck"],["1-2-12","储位管理","cw"],["2","业务模块",""],["2-1","订单管理","we"],["2-2","产品管理","weer"]])
// 菜单数据
// const menuData = ref([
//     {
//         id: "1",
//         title: '系统管理',
//         open: false,
//         children: [
//             {
//                 id: "1-1",
//                 title: '系统资料',
//                 open: false,
//                 children: [
//                     { id: "1-1-1", title: '线别', page_name: 'line' },
//                     { id: "1-1-2", title: '部门', page_name: 'department' },
//                     { id: "1-1-3", title: '分组', page_name: 'usergroup' },
//                     { id: "1-1-4", title: '角色', page_name: 'role' },
//                     { id: "1-1-5", title: '模块管理', page_name: 'model' },
//                     { id: "1-1-6", title: '员工', page_name: 'user' },
//                 ]
//             },
//             {
//                 id: "1-2",
//                 title: '仓库管理',
//                 open: false,
//                 children: [
//                     { id: 1-2-1, title: '仓位管理', page_name: 'ck' },
//                     { id: 1-2-2, title: '储位管理', page_name: 'cw' },
//                 ]
//             }
//         ]
//     },
//     {
//         id: 2,
//         title: '业务模块',
//         open: false,
//         children: [
//             { id: 2-1, title: '订单管理', page_name: '订单管理详情...' },
//             { id: 2-2, title: '产品管理', page_name: '产品管理详情...' },
//         ]
//     },
//     {
//         id: 3,
//         title: '设置',
//         open: false,
//         page_name: '设置页面内容'
//     }
// ])


// 菜单选项
const menuOptions = computed(() => {
    const options = []
    const flatten = (menus, level = 0) => {
        menus.forEach(menu => {
            options.push({
                id: menu.id,
                title: '├ '.repeat(level) + menu.title
            })
            if (menu.children && menu.children.length > 0) {
                flatten(menu.children, level + 1)
            }
        })
    }
    flatten(menuData.value)
    return options
})

const onParentChange = (e) => {
    const index = e.detail.value
    const selected = menuOptions.value[index]
    newMenu.parentId = selected.id
    selectedParentTitle.value = selected.title
}

const openAddModal = () => {
    newMenu.title = ''
    newMenu.page_name = ''
    newMenu.parentId = null
    selectedParentTitle.value = ''
    addPopup.value.open()
}

const closeAddModal = () => {
    addPopup.value.close()
}


const onMenuClick = (item) => {
    uni.navigateTo({
        url:"/pages/"+item.page_name+"/"+item.page_name
    })
}
</script>

<style lang="scss" scoped>
.workbenches {
    height: 100vh;
    display: flex;
    flex-direction: column;
    background-color: #f5f5f5;

    .menu-container {
        flex: 1;
        overflow-y: auto;
        padding: 25rpx;
    }

}
</style>