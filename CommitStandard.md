# 提交信息的结构

每次提交信息应该包括以下三个部分：

- **类型（Type）**：描述提交的性质，例如是新增功能、修复问题还是优化代码。
- **简要描述（Subject）**：简明扼要地说明这次提交的主要内容。
- **详细描述（Body）**：（可选）如果需要，可以进一步解释提交的背景、解决的问题或实现的细节。

## 格式示例：
```plaintext
<类型>: <简要描述>

<详细描述>
```

---

## 类型（Type）的分类

以下是一些常见的提交类型，你可以根据实际情况选择或扩展：

- `feat`：新增功能（feature）
- `fix`：修复问题（bug fix）
- `docs`：更新文档（documentation）
- `style`：代码格式化（不影响代码运行的改动，如空格、缩进、分号等）
- `refactor`：代码重构（优化代码结构，不添加新功能也不修复问题）
- `test`：添加测试用例
- `chore`：其他维护性工作（如更新依赖、配置文件等）
- `build`：构建系统或外部依赖的变更
- `ci`：持续集成（CI）相关配置的变更

---

## 简要描述（Subject）

- **简洁明了**：尽量控制在50个字符以内，确保在GitHub提交列表中一目了然。
- **使用动词短语**：以动词开头，例如：
  - `Add login feature`
  - `Fix bug in level 1`
- **避免使用感叹号**：保持语气中性。

---

## 详细描述（Body）

- **可选**：如果提交内容比较复杂，可以在简要描述后添加详细描述。
- **换行规则**：建议每行不超过72个字符，方便在终端中阅读。
- **内容包括**：
  - **问题背景**（为什么要做这个提交）。
  - **解决方案**（做了哪些改动）。
  - **相关问题**（例如修复了哪个Issue）。

---

## 示例

### 示例1：修复一个具体问题
```plaintext
fix: fix bug in player movement

Player movement was not working correctly when moving diagonally.
Fixed by updating the movement logic.
```

### 示例2：新增功能
```plaintext
feat: add new enemy type

Added a new enemy type called "Dragon" with the following features:
- Fire breath attack
- Higher health points
- New animation assets
```

### 示例3：代码重构
```plaintext
refactor: optimize game loop

Refactored the game loop to improve performance.
Removed unnecessary calculations and optimized rendering logic.
```

### 示例4：文档更新
```plaintext
docs: update README with new instructions

Added instructions on how to run the game in debug mode.
Updated the setup guide for new developers.