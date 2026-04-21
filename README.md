

# Royal Run 皇家跑酷

## 核心学习点





![image-20260421222814009](./README.assets/image-20260421222814009.png)

## TODO 



- [ ] Procedural generation[程序化生成]
  - [ ] ![image-20260421235402653](./README.assets/inf_gen_platform.gif)



---

## 一、核心游戏开发系统
1.  **Procedural generation（程序化生成）**
    -   学习如何通过算法自动生成关卡、地形、物体等内容，而不是手动放置。
    -   常用于随机地图、无限关卡、随机道具生成等场景。

2.  **Rigidbody physics（刚体物理系统）**
    -   掌握 Unity `Rigidbody` 的核心用法，包括受力、速度、重力、碰撞响应等。
    -   了解如何通过代码控制物体的物理运动，实现移动、跳跃、弹射等效果。

3.  **Physics materials（物理材质）**
    -   学习使用 `Physic Material` 来调整物体的摩擦系数、弹性（Bounciness）。
    -   实现冰面、橡胶、金属等不同表面的物理效果。

4.  **Handling collision（碰撞处理）**
    -   学习 Unity 碰撞检测的完整流程，包括 `OnCollisionEnter/Stay/Exit`、`OnTriggerEnter/Stay/Exit`。
    -   掌握如何区分碰撞体（Collider）与触发器（Trigger），以及它们的应用场景。

5.  **Animator transitions（动画器状态过渡）**
    -   学习使用 Unity `Animator` 系统管理角色动画状态机。
    -   掌握状态之间的过渡条件、参数控制（如速度、状态机逻辑）。

6.  **Inspector attributes（Inspector 面板属性控制）**
    -   学习使用 C# 属性（如 `[SerializeField]`, `[Header]`, `[Tooltip]`, `[Range]` 等）自定义 Inspector 面板。
    -   提升脚本的可配置性和编辑器友好度。

---

## 二、C# 编程进阶内容
-   **Lists（列表）**：使用 `List<T>` 管理动态数据集合，替代数组，处理可变数量的游戏对象/数据。
-   **Inheritance（继承）**：学习面向对象编程中的继承与多态，编写可复用、可扩展的类结构。
-   **Dependency injection（依赖注入）**：理解依赖注入的概念，降低代码耦合度，实现模块化设计。
-   **New keywords（C# 新关键字/特性）**：学习 Unity 开发中常用的新语法，如 `readonly`, `static`, `virtual/override`, `interface`, `delegate` 等。

---

## 三、整体定位
这是一套**偏实战向的 Unity 游戏开发教程**，既包含了物理、动画、场景生成等核心游戏系统，也系统覆盖了 C# 面向对象与进阶编程，适合想要从基础 Unity 过渡到完整项目开发的学习者
