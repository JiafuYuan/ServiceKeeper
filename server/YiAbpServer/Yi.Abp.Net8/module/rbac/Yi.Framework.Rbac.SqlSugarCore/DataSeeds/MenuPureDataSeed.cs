using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Yi.Framework.Rbac.Domain.Entities;
using Yi.Framework.Rbac.Domain.Shared.Consts;
using Yi.Framework.Rbac.Domain.Shared.Enums;
using Yi.Framework.SqlSugarCore.Abstractions;

namespace Yi.Framework.Rbac.SqlSugarCore.DataSeeds
{
    public class MenuPureDataSeed : IDataSeedContributor, ITransientDependency
    {
        private readonly ISqlSugarRepository<MenuAggregateRoot> _repository;
        private readonly IGuidGenerator _guidGenerator;

        public MenuPureDataSeed(ISqlSugarRepository<MenuAggregateRoot> repository, IGuidGenerator guidGenerator)
        {
            _repository = repository;
            _guidGenerator = guidGenerator;
        }

        public async Task SeedAsync(DataSeedContext context)
        {
            var existingMenus = await _repository._DbQueryable
                .Where(x => !x.IsDeleted && x.MenuSource == MenuSourceEnum.Pure)
                .ToListAsync();

            var toInsert = new List<MenuAggregateRoot>();

            EnsureServiceKeeperMenus(existingMenus, toInsert);
            EnsureSystemMenus(existingMenus, toInsert);

            if (toInsert.Count > 0)
            {
                ApplyDefaults(toInsert);
                await _repository.InsertManyAsync(toInsert);
            }

            await EnsureAdminRoleMenusAsync(existingMenus);
        }

        private void EnsureServiceKeeperMenus(
            List<MenuAggregateRoot> existingMenus,
            List<MenuAggregateRoot> toInsert)
        {
            var keeperRoot = EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: Guid.Empty,
                menuName: "服务托管",
                menuType: MenuTypeEnum.Catalogue,
                router: "/keeper",
                component: null,
                routerName: null,
                permissionCode: null,
                menuIcon: "ri:server-line",
                orderNum: 10);

            var servicesMenu = EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: keeperRoot.Id,
                menuName: "服务管理",
                menuType: MenuTypeEnum.Menu,
                router: "/keeper/services",
                component: "keeper/services/index",
                routerName: "KeeperServices",
                permissionCode: "keeper:service:list",
                menuIcon: "ri:apps-2-line",
                orderNum: 1);

            foreach (var (name, code, order) in new[]
            {
                ("服务新增", "keeper:service:add", 100),
                ("服务修改", "keeper:service:edit", 99),
                ("服务删除", "keeper:service:remove", 98),
                ("服务控制", "keeper:service:control", 97),
                ("配置查看", "keeper:config:read", 96),
                ("配置编辑", "keeper:config:edit", 95)
            })
            {
                EnsureButtonPermission(existingMenus, toInsert, servicesMenu.Id, name, code, order);
            }

            EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: keeperRoot.Id,
                menuName: "运行监控",
                menuType: MenuTypeEnum.Menu,
                router: "/keeper/monitor",
                component: "keeper/monitor/index",
                routerName: "KeeperMonitor",
                permissionCode: "keeper:monitor:view",
                menuIcon: "ri:pulse-line",
                orderNum: 2);

            var upgradesMenu = EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: keeperRoot.Id,
                menuName: "升级与回滚",
                menuType: MenuTypeEnum.Menu,
                router: "/keeper/upgrades",
                component: "keeper/upgrades/index",
                routerName: "KeeperUpgrades",
                permissionCode: "keeper:upgrade:list",
                menuIcon: "ri:upload-cloud-2-line",
                orderNum: 3);

            foreach (var (name, code, order) in new[]
            {
                ("执行升级", "keeper:upgrade:execute", 100),
                ("执行回滚", "keeper:upgrade:rollback", 99)
            })
            {
                EnsureButtonPermission(existingMenus, toInsert, upgradesMenu.Id, name, code, order);
            }

            var notificationsMenu = EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: keeperRoot.Id,
                menuName: "通知设置",
                menuType: MenuTypeEnum.Menu,
                router: "/keeper/notifications",
                component: "keeper/notifications/index",
                routerName: "KeeperNotifications",
                permissionCode: "keeper:notify:list",
                menuIcon: "ri:notification-3-line",
                orderNum: 4);

            foreach (var (name, code, order) in new[]
            {
                ("通知编辑", "keeper:notify:edit", 100),
                ("通知测试", "keeper:notify:test", 99)
            })
            {
                EnsureButtonPermission(existingMenus, toInsert, notificationsMenu.Id, name, code, order);
            }
        }

        private void EnsureSystemMenus(
            List<MenuAggregateRoot> existingMenus,
            List<MenuAggregateRoot> toInsert)
        {
            var system = EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: Guid.Empty,
                menuName: "系统管理",
                menuType: MenuTypeEnum.Catalogue,
                router: "/system",
                component: null,
                routerName: null,
                permissionCode: null,
                menuIcon: "ri:settings-3-line",
                orderNum: 100);

            // 用户管理
            var user = EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: system.Id,
                menuName: "用户管理",
                menuType: MenuTypeEnum.Menu,
                router: "/system/user/index",
                component: "system/user/index",
                routerName: "SystemUser",
                permissionCode: "system:user:list",
                menuIcon: "ri:admin-line",
                orderNum: 100);

            foreach (var (name, code) in new[]
            {
                ("用户查询", "system:user:query"),
                ("用户新增", "system:user:add"),
                ("用户修改", "system:user:edit"),
                ("用户删除", "system:user:remove"),
                ("重置密码", "system:user:resetPwd")
            })
            {
                EnsureButtonPermission(existingMenus, toInsert, user.Id, name, code, 100);
            }

            // 角色管理
            var role = EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: system.Id,
                menuName: "角色管理",
                menuType: MenuTypeEnum.Menu,
                router: "/system/role/index",
                component: "system/role/index",
                routerName: "SystemRole",
                permissionCode: "system:role:list",
                menuIcon: "ri:admin-fill",
                orderNum: 99);

            foreach (var (name, code) in new[]
            {
                ("角色查询", "system:role:query"),
                ("角色新增", "system:role:add"),
                ("角色修改", "system:role:edit"),
                ("角色删除", "system:role:remove")
            })
            {
                EnsureButtonPermission(existingMenus, toInsert, role.Id, name, code, 100);
            }

            // 菜单管理
            var menu = EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: system.Id,
                menuName: "菜单管理",
                menuType: MenuTypeEnum.Menu,
                router: "/system/menu/index",
                component: "system/menu/index",
                routerName: "SystemMenu",
                permissionCode: "system:menu:list",
                menuIcon: "ep:menu",
                orderNum: 98);

            foreach (var (name, code) in new[]
            {
                ("菜单查询", "system:menu:query"),
                ("菜单新增", "system:menu:add"),
                ("菜单修改", "system:menu:edit"),
                ("菜单删除", "system:menu:remove")
            })
            {
                EnsureButtonPermission(existingMenus, toInsert, menu.Id, name, code, 100);
            }

            // 部门管理
            var dept = EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: system.Id,
                menuName: "部门管理",
                menuType: MenuTypeEnum.Menu,
                router: "/system/dept/index",
                component: "system/dept/index",
                routerName: "SystemDept",
                permissionCode: "system:dept:list",
                menuIcon: "ri:git-branch-line",
                orderNum: 97);

            foreach (var (name, code) in new[]
            {
                ("部门查询", "system:dept:query"),
                ("部门新增", "system:dept:add"),
                ("部门修改", "system:dept:edit"),
                ("部门删除", "system:dept:remove")
            })
            {
                EnsureButtonPermission(existingMenus, toInsert, dept.Id, name, code, 100);
            }

            // 操作审计日志
            EnsureMenuNode(
                existingMenus,
                toInsert,
                parentId: system.Id,
                menuName: "操作日志",
                menuType: MenuTypeEnum.Menu,
                router: "/system/audit/index",
                component: "system/audit/index",
                routerName: "Audit",
                permissionCode: "monitor:operlog:list",
                menuIcon: "ri:history-fill",
                orderNum: 96);
        }

        private MenuAggregateRoot EnsureMenuNode(
            List<MenuAggregateRoot> existingMenus,
            List<MenuAggregateRoot> toInsert,
            Guid parentId,
            string menuName,
            MenuTypeEnum menuType,
            string router,
            string? component,
            string? routerName,
            string? permissionCode,
            string? menuIcon,
            int orderNum)
        {
            var found = existingMenus.FirstOrDefault(m =>
                !string.IsNullOrWhiteSpace(m.Router) &&
                string.Equals(m.Router, router, StringComparison.OrdinalIgnoreCase));

            if (found == null && !string.IsNullOrWhiteSpace(permissionCode))
            {
                found = existingMenus.FirstOrDefault(m =>
                    !string.IsNullOrWhiteSpace(m.PermissionCode) &&
                    string.Equals(m.PermissionCode, permissionCode, StringComparison.OrdinalIgnoreCase));
            }

            if (found == null)
            {
                found = existingMenus.FirstOrDefault(m =>
                    m.ParentId == parentId &&
                    m.MenuType == menuType &&
                    string.Equals(m.MenuName, menuName, StringComparison.OrdinalIgnoreCase));
            }

            if (found != null)
            {
                return found;
            }

            var created = new MenuAggregateRoot(_guidGenerator.Create(), parentId)
            {
                MenuName = menuName,
                MenuType = menuType,
                Router = router,
                Component = component,
                RouterName = routerName,
                PermissionCode = permissionCode,
                MenuIcon = menuIcon,
                OrderNum = orderNum
            };

            existingMenus.Add(created);
            toInsert.Add(created);
            return created;
        }

        private void EnsureButtonPermission(
            List<MenuAggregateRoot> existingMenus,
            List<MenuAggregateRoot> toInsert,
            Guid parentId,
            string menuName,
            string permissionCode,
            int orderNum)
        {
            var exists = existingMenus.Any(m =>
                !string.IsNullOrWhiteSpace(m.PermissionCode) &&
                string.Equals(m.PermissionCode, permissionCode, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                return;
            }

            var created = new MenuAggregateRoot(_guidGenerator.Create(), parentId)
            {
                MenuName = menuName,
                PermissionCode = permissionCode,
                MenuType = MenuTypeEnum.Component,
                OrderNum = orderNum
            };

            existingMenus.Add(created);
            toInsert.Add(created);
        }

        private async Task EnsureAdminRoleMenusAsync(List<MenuAggregateRoot> allPureMenus)
        {
            var db = _repository._Db;
            if (!db.DbMaintenance.IsAnyTable("Role", false) ||
                !db.DbMaintenance.IsAnyTable("RoleMenu", false))
            {
                return;
            }

            var adminRole = await db.Queryable<RoleAggregateRoot>()
                .Where(r => !r.IsDeleted && r.RoleCode == UserConst.AdminRolesCode)
                .FirstAsync();

            if (adminRole == null)
            {
                return;
            }

            var existingMenuIds = (await db.Queryable<RoleMenuEntity>()
                .Where(rm => rm.RoleId == adminRole.Id)
                .Select(rm => rm.MenuId)
                .ToListAsync()).ToHashSet();

            var missingLinks = allPureMenus
                .Where(m => !existingMenuIds.Contains(m.Id))
                .Select(m => new RoleMenuEntity
                {
                    RoleId = adminRole.Id,
                    MenuId = m.Id
                })
                .ToList();

            if (missingLinks.Count > 0)
            {
                await db.Insertable(missingLinks).ExecuteCommandAsync();
            }
        }

        private static void ApplyDefaults(List<MenuAggregateRoot> entities)
        {
            entities.ForEach(m =>
            {
                m.IsDeleted = false;
                m.State = true;
                m.MenuSource = MenuSourceEnum.Pure;
                m.IsShow = true;
                m.IsCache = true;
            });
        }
    }
}
