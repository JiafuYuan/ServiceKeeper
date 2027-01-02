var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e) {
        reject(e);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e) {
        reject(e);
      }
    };
    var step = (x2) => x2.done ? resolve(x2.value) : Promise.resolve(x2.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as ae, q as p, v as se, J as le, A as ne, aN as ie, aO as oe, L as ce, r as g, j as re, o as r, c as f, b as n, i as a, f as l, S as ue, U as s, g as u, h as y, V as D, e as E, Q as O, R as de, P as K, a5 as pe, w as fe, aP as q, aA as x, __tla as __tla_0 } from "./index-BcuqSTbG.js";
import { u as L, __tla as __tla_1 } from "./hooks-CTm_qQ5H.js";
import { _ as ve, __tla as __tla_2 } from "./LogViewerDrawer.vue_vue_type_script_setup_true_lang-B5IZV03G.js";
import { _ as ye, __tla as __tla_3 } from "./ConfigDrawer.vue_vue_type_script_setup_true_lang-nzI8akbS.js";
import { g as me, b as _e, r as ge, c as he, p as xe, __tla as __tla_4 } from "./monitor-B48S6hj3.js";
import { r as be, __tla as __tla_5 } from "./service-D51CG3Ye.js";
import { __tla as __tla_6 } from "./config-DFZwm2OB.js";
import { __tla as __tla_7 } from "./ConfigDiffDialog-Db7RH2cR.js";
let yt;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_3;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_4;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_5;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_6;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_7;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let ke, Ce, Re, we, Se, Ne, Be, $e, ze, Me, Ie, Ae, He, Te, De, Ee, Le, Pe, Ue, Ve, je, Fe, Oe, Ke, qe, Ge, Je, Qe, We, Xe, Ye, Ze, et, tt, at, st, lt, nt;
  ke = {
    class: "main"
  };
  Ce = {
    class: "flex flex-wrap items-center justify-between gap-3"
  };
  Re = {
    class: "flex flex-wrap items-center gap-3"
  };
  we = {
    class: "flex items-center gap-2"
  };
  Se = {
    class: "font-semibold text-sm"
  };
  Ne = {
    class: "text-xs text-gray-500"
  };
  Be = {
    class: "text-xs text-gray-500"
  };
  $e = {
    class: "flex flex-wrap items-center gap-3"
  };
  ze = {
    class: "flex items-center gap-1.5 text-xs text-gray-600"
  };
  Me = l("span", null, "\u81EA\u52A8\u5237\u65B0 (5s)", -1);
  Ie = {
    class: "grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-5 gap-3 mb-3"
  };
  Ae = {
    class: "flex items-center justify-between"
  };
  He = {
    class: "text-xs text-gray-500"
  };
  Te = {
    class: "text-2xl font-bold mt-1"
  };
  De = {
    class: "flex flex-wrap items-center justify-between gap-3"
  };
  Ee = {
    class: "flex flex-wrap items-center gap-x-4 gap-y-1.5 text-xs"
  };
  Le = {
    class: "flex items-center gap-2"
  };
  Pe = l("span", {
    class: "font-semibold text-sm text-gray-800 dark:text-gray-100"
  }, " \u8F6E\u8F6C\u6E05\u7406\u7B56\u7565 ", -1);
  Ue = {
    class: "text-gray-500"
  };
  Ve = {
    class: "text-gray-500"
  };
  je = {
    class: "text-gray-500"
  };
  Fe = {
    class: "flex flex-wrap items-center gap-3 text-xs"
  };
  Oe = {
    key: 0,
    class: "text-gray-500"
  };
  Ke = {
    key: 1,
    class: "text-gray-400"
  };
  qe = l("div", {
    class: "flex items-center justify-between"
  }, [
    l("span", {
      class: "font-semibold"
    }, "\u6258\u7BA1\u670D\u52A1\u5B9E\u65F6\u72B6\u6001\u5FEB\u7167"),
    l("span", {
      class: "text-xs text-gray-400"
    }, " \u53EA\u8BFB\u63A2\u6D4B Windows SCM \u4E0E\u8FDB\u7A0B\u5185\u5B58\uFF0C\u96F6\u5199\u5165\u6743\u9650\u9700\u6C42 ")
  ], -1);
  Ge = {
    class: "font-mono font-medium"
  };
  Je = {
    class: "text-xs text-gray-400 truncate"
  };
  Qe = {
    class: "flex items-center gap-1.5 flex-wrap"
  };
  We = {
    key: 0,
    class: "text-xs font-mono text-gray-500"
  };
  Xe = {
    key: 0,
    class: "font-mono"
  };
  Ye = {
    key: 1,
    class: "text-gray-400"
  };
  Ze = {
    key: 1,
    class: "text-gray-400"
  };
  et = {
    key: 0,
    class: "font-mono"
  };
  tt = {
    key: 1,
    class: "text-gray-400"
  };
  at = {
    class: "text-xs text-gray-500"
  };
  st = {
    class: "text-xs text-gray-500"
  };
  lt = {
    class: "flex items-center gap-1"
  };
  nt = 5e3;
  yt = ae({
    name: "KeeperMonitor",
    __name: "index",
    setup(it) {
      const b = p(false), N = p(false), k = p(true), d = p(null), o = p(null), B = p(false), $ = p({}), z = p({}), M = p(false), P = p(null), I = p(false), U = p(null);
      let C = null;
      const R = {
        Unknown: {
          label: "\u672A\u77E5",
          type: "info"
        },
        NotInstalled: {
          label: "\u672A\u5B89\u88C5",
          type: "info"
        },
        Stopped: {
          label: "\u5DF2\u505C\u6B62",
          type: "warning"
        },
        Starting: {
          label: "\u542F\u52A8\u4E2D",
          type: "primary"
        },
        Running: {
          label: "\u8FD0\u884C\u4E2D",
          type: "success"
        },
        Stopping: {
          label: "\u505C\u6B62\u4E2D",
          type: "warning"
        },
        Paused: {
          label: "\u5DF2\u6682\u505C",
          type: "warning"
        },
        Error: {
          label: "\u5F02\u5E38",
          type: "danger"
        }
      }, V = {
        Healthy: {
          label: "\u5065\u5EB7",
          type: "success"
        },
        Unhealthy: {
          label: "\u5F02\u5E38",
          type: "danger"
        },
        Unknown: {
          label: "\u5F85\u63A2\u6D4B",
          type: "info"
        },
        NotConfigured: {
          label: "\u672A\u914D\u7F6E",
          type: "info"
        }
      };
      function j(t) {
        if (!t || t <= 0) return "0 B";
        const i = [
          "B",
          "KB",
          "MB",
          "GB"
        ];
        let c = t, h = 0;
        for (; c >= 1024 && h < i.length - 1; ) c /= 1024, h++;
        return `${h === 0 ? c : c.toFixed(1)} ${i[h]}`;
      }
      const G = se(() => {
        var _a, _b, _c, _d, _e2, _f, _g;
        const t = d.value;
        return [
          {
            title: "\u6258\u7BA1\u670D\u52A1\u603B\u6570",
            value: (_a = t == null ? void 0 : t.totalCount) != null ? _a : 0,
            color: "#409EFF",
            bg: "#ecf5ff",
            icon: "ri:server-line"
          },
          {
            title: "\u8FD0\u884C\u4E2D",
            value: (_b = t == null ? void 0 : t.runningCount) != null ? _b : 0,
            color: "#67C23A",
            bg: "#f0f9eb",
            icon: "ri:checkbox-circle-line"
          },
          {
            title: "\u5DF2\u505C\u6B62",
            value: (_c = t == null ? void 0 : t.stoppedCount) != null ? _c : 0,
            color: "#E6A23C",
            bg: "#fdf6ec",
            icon: "ri:pause-circle-line"
          },
          {
            title: "\u672A\u5B89\u88C5",
            value: (_d = t == null ? void 0 : t.notInstalledCount) != null ? _d : 0,
            color: "#909399",
            bg: "#f4f4f5",
            icon: "ri:download-cloud-line"
          },
          {
            title: "\u5F02\u5E38\u6570",
            value: (_e2 = t == null ? void 0 : t.errorCount) != null ? _e2 : 0,
            color: ((_f = t == null ? void 0 : t.errorCount) != null ? _f : 0) > 0 ? "#F56C6C" : "#67C23A",
            bg: ((_g = t == null ? void 0 : t.errorCount) != null ? _g : 0) > 0 ? "#fef0f0" : "#f0f9eb",
            icon: "ri:alert-line"
          }
        ];
      });
      function w() {
        C !== null && (clearInterval(C), C = null);
      }
      function A() {
        w(), k.value && (C = setInterval(() => {
          m(true);
        }, nt));
      }
      function m(t = false) {
        return __async(this, null, function* () {
          t || (b.value = true);
          try {
            const i = yield me();
            d.value = i.data;
          } catch (e) {
          } finally {
            t || (b.value = false);
          }
        });
      }
      function H() {
        return __async(this, null, function* () {
          try {
            const t = yield _e();
            o.value = t.data;
          } catch (e) {
          }
        });
      }
      function J() {
        return __async(this, null, function* () {
          try {
            yield q.confirm("\u786E\u5B9A\u7ACB\u5373\u6267\u884C\u4E00\u6B21\u5907\u4EFD\u4E0E\u5BA1\u8BA1\u65E5\u5FD7\u8F6E\u8F6C\u6E05\u7406\u5417\uFF1F\u6B63\u5728\u5347\u7EA7/\u56DE\u6EDA\u4E2D\u7684\u670D\u52A1\u5907\u4EFD\u53CA\u81F3\u5C11 1 \u4EFD\u6700\u65B0\u5907\u4EFD\u5C06\u88AB\u81EA\u52A8\u4FDD\u62A4\u3002", "\u786E\u8BA4\u6267\u884C\u8F6E\u8F6C\u6E05\u7406", {
              confirmButtonText: "\u7ACB\u5373\u6E05\u7406",
              cancelButtonText: "\u53D6\u6D88",
              type: "warning"
            });
          } catch (e) {
            return;
          }
          B.value = true;
          try {
            const i = (yield ge()).data;
            i.isSuccess ? x(`\u8F6E\u8F6C\u6E05\u7406\u5B8C\u6210\uFF1A\u5220\u9664\u5907\u4EFD ${i.deletedBackupCount} \u4EFD\uFF08\u91CA\u653E ${j(i.freedBytes)}\uFF09\uFF0C\u6E05\u7406\u5347\u7EA7\u65E5\u5FD7 ${i.deletedUpgradeLogCount} \u6761\u3001\u901A\u77E5\u8BB0\u5F55 ${i.deletedNotificationRecordCount} \u6761`, {
              type: "success"
            }) : x(`\u8F6E\u8F6C\u6E05\u7406\u672A\u5B8C\u5168\u6210\u529F\uFF1A${i.errorMessage || "\u672A\u77E5\u9519\u8BEF"}`, {
              type: "error"
            }), yield H();
          } catch (e) {
          } finally {
            B.value = false;
          }
        });
      }
      function Q(t) {
        return __async(this, null, function* () {
          z.value[t.serviceId] = true;
          try {
            const c = (yield he(t.serviceId)).data;
            x(`\u300C${t.serviceName}\u300D\u63A2\u6D3B${c.isHealthy ? "\u5065\u5EB7" : "\u5F02\u5E38"}\uFF08${c.latencyMs}ms\uFF09\uFF1A${c.message}`, {
              type: c.isHealthy ? "success" : "error"
            }), yield m(true);
          } catch (e) {
          } finally {
            z.value[t.serviceId] = false;
          }
        });
      }
      function W() {
        return __async(this, null, function* () {
          N.value = true;
          try {
            const t = yield xe();
            d.value = t.data, x("\u5168\u91CF\u76D1\u63A7\u5DE1\u68C0\u5DF2\u5B8C\u6210", {
              type: "success"
            });
          } catch (e) {
          } finally {
            N.value = false;
          }
        });
      }
      function X(t) {
        P.value = {
          id: t.serviceId,
          serviceName: t.serviceName,
          displayName: t.displayName
        }, M.value = true;
      }
      function Y(t) {
        U.value = {
          id: t.serviceId,
          serviceName: t.serviceName,
          displayName: t.displayName
        }, I.value = true;
      }
      function Z(t) {
        return __async(this, null, function* () {
          try {
            yield q.confirm(`\u786E\u5B9A\u91CD\u542F\u670D\u52A1\u300C${t.serviceName}\u300D\u5417\uFF1F`, "\u786E\u8BA4\u91CD\u542F\u670D\u52A1", {
              confirmButtonText: "\u786E\u8BA4\u91CD\u542F",
              cancelButtonText: "\u53D6\u6D88",
              type: "warning"
            });
          } catch (e) {
            return;
          }
          $.value[t.serviceId] = true;
          try {
            const i = yield be(t.serviceId);
            x(i.data.message || "\u91CD\u542F\u64CD\u4F5C\u5DF2\u5B8C\u6210", {
              type: i.data.isSuccess ? "success" : "error"
            }), yield m(true);
          } catch (e) {
          } finally {
            $.value[t.serviceId] = false;
          }
        });
      }
      return le(k, (t) => {
        t ? A() : w();
      }), ne(() => {
        m(), H(), A();
      }), ie(() => {
        m(true), H(), A();
      }), oe(() => {
        w();
      }), ce(() => {
        w();
      }), (t, i) => {
        const c = g("el-tag"), h = g("el-switch"), _ = g("el-button"), S = g("el-card"), v = g("el-table-column"), F = g("el-tooltip"), ee = g("el-table"), te = re("loading");
        return r(), f("div", ke, [
          n(S, {
            shadow: "never",
            class: "mb-3"
          }, {
            default: a(() => {
              var _a, _b, _c, _d, _e2, _f;
              return [
                l("div", Ce, [
                  l("div", Re, [
                    l("div", we, [
                      l("span", {
                        class: ue([
                          "inline-block w-2.5 h-2.5 rounded-full",
                          ((_a = d.value) == null ? void 0 : _a.engine.isEngineRunning) ? "bg-green-500 animate-pulse" : "bg-red-500"
                        ])
                      }, null, 2),
                      l("span", Se, " \u540E\u53F0\u76D1\u63A7\u5F15\u64CE\uFF1A" + s(((_b = d.value) == null ? void 0 : _b.engine.isEngineRunning) ? "\u8FD0\u884C\u4E2D" : "\u672A\u8FD0\u884C"), 1)
                    ]),
                    n(c, {
                      size: "small",
                      effect: "plain"
                    }, {
                      default: a(() => {
                        var _a2, _b2;
                        return [
                          u(" \u5468\u671F " + s((_b2 = (_a2 = d.value) == null ? void 0 : _a2.engine.intervalSeconds) != null ? _b2 : 10) + "s ", 1)
                        ];
                      }),
                      _: 1
                    }),
                    l("span", Ne, " \u6700\u8FD1\u5FC3\u8DF3\uFF1A" + s(((_c = d.value) == null ? void 0 : _c.engine.lastHeartbeatTime) || "\u7B49\u5F85\u9996\u8F6E\u5FC3\u8DF3"), 1),
                    l("span", Be, " \u7D2F\u8BA1\u5DE1\u68C0\uFF1A" + s((_e2 = (_d = d.value) == null ? void 0 : _d.engine.totalPollCycles) != null ? _e2 : 0) + " \u8F6E ", 1),
                    ((_f = d.value) == null ? void 0 : _f.nssm) ? (r(), y(c, {
                      key: 0,
                      size: "small",
                      type: d.value.nssm.isAvailable ? "success" : "danger"
                    }, {
                      default: a(() => [
                        u(" NSSM " + s(d.value.nssm.isAvailable ? d.value.nssm.version || "\u53EF\u7528" : "\u672A\u5C31\u7EEA"), 1)
                      ]),
                      _: 1
                    }, 8, [
                      "type"
                    ])) : D("", true)
                  ]),
                  l("div", $e, [
                    l("div", ze, [
                      Me,
                      n(h, {
                        modelValue: k.value,
                        "onUpdate:modelValue": i[0] || (i[0] = (e) => k.value = e),
                        size: "small"
                      }, null, 8, [
                        "modelValue"
                      ])
                    ]),
                    n(_, {
                      size: "small",
                      icon: E(L)("ep:refresh"),
                      loading: b.value,
                      onClick: i[1] || (i[1] = (e) => m())
                    }, {
                      default: a(() => [
                        u(" \u5237\u65B0\u5FEB\u7167 ")
                      ]),
                      _: 1
                    }, 8, [
                      "icon",
                      "loading"
                    ]),
                    n(_, {
                      type: "primary",
                      size: "small",
                      icon: E(L)("ri:pulse-line"),
                      loading: N.value,
                      onClick: W
                    }, {
                      default: a(() => [
                        u(" \u7ACB\u5373\u5DE1\u68C0 ")
                      ]),
                      _: 1
                    }, 8, [
                      "icon",
                      "loading"
                    ])
                  ])
                ])
              ];
            }),
            _: 1
          }),
          l("div", Ie, [
            (r(true), f(O, null, de(G.value, (e) => (r(), y(S, {
              key: e.title,
              shadow: "hover"
            }, {
              default: a(() => [
                l("div", Ae, [
                  l("div", null, [
                    l("div", He, s(e.title), 1),
                    l("div", Te, s(e.value), 1)
                  ]),
                  l("div", {
                    class: "w-10 h-10 rounded-lg flex items-center justify-center",
                    style: K({
                      backgroundColor: e.bg
                    })
                  }, [
                    (r(), y(pe(E(L)(e.icon)), {
                      style: K({
                        color: e.color,
                        fontSize: "20px"
                      })
                    }, null, 8, [
                      "style"
                    ]))
                  ], 4)
                ])
              ]),
              _: 2
            }, 1024))), 128))
          ]),
          o.value ? (r(), y(S, {
            key: 0,
            shadow: "never",
            class: "mb-3"
          }, {
            default: a(() => [
              l("div", De, [
                l("div", Ee, [
                  l("div", Le, [
                    Pe,
                    n(c, {
                      size: "small",
                      type: o.value.policy.enabled ? "success" : "info",
                      effect: "light"
                    }, {
                      default: a(() => [
                        u(s(o.value.policy.enabled ? "\u5DF2\u542F\u7528" : "\u5DF2\u5173\u95ED"), 1)
                      ]),
                      _: 1
                    }, 8, [
                      "type"
                    ])
                  ]),
                  l("span", Ue, " \u5468\u671F\uFF1A\u6BCF " + s(o.value.policy.cleanupIntervalHours) + " \u5C0F\u65F6 ", 1),
                  l("span", Ve, " \u5907\u4EFD\u4FDD\u7559\uFF1A" + s(o.value.policy.maxBackupsPerService > 0 ? `\u6700\u591A ${o.value.policy.maxBackupsPerService} \u4EFD` : "\u4E0D\u9650\u4EFD\u6570") + "\uFF08\u81F3\u5C11\u4FDD\u7559 " + s(o.value.policy.minBackupsToKeep) + " \u4EFD\uFF09/ " + s(o.value.policy.backupRetentionDays > 0 ? `${o.value.policy.backupRetentionDays} \u5929` : "\u4E0D\u9650\u5929\u6570"), 1),
                  l("span", je, " \u5BA1\u8BA1\u7559\u5B58\uFF1A\u5347\u7EA7\u65E5\u5FD7 " + s(o.value.policy.upgradeLogRetentionDays > 0 ? `${o.value.policy.upgradeLogRetentionDays} \u5929` : "\u6C38\u4E45") + " \xB7 \u901A\u77E5\u8BB0\u5F55 " + s(o.value.policy.notificationRecordRetentionDays > 0 ? `${o.value.policy.notificationRecordRetentionDays} \u5929` : "\u6C38\u4E45"), 1)
                ]),
                l("div", Fe, [
                  o.value.lastRun ? (r(), f("span", Oe, [
                    u(" \u4E0A\u6B21\u6E05\u7406\uFF1A" + s(o.value.lastRun.executedAt) + " \xB7 ", 1),
                    n(c, {
                      size: "small",
                      type: o.value.lastRun.isSuccess ? "success" : "danger",
                      effect: "plain"
                    }, {
                      default: a(() => [
                        u(s(o.value.lastRun.isSuccess ? "\u6210\u529F" : "\u5F02\u5E38"), 1)
                      ]),
                      _: 1
                    }, 8, [
                      "type"
                    ]),
                    u(" \u5220\u5907\u4EFD " + s(o.value.lastRun.deletedBackupCount) + " \u4EFD\uFF08" + s(j(o.value.lastRun.freedBytes)) + "\uFF09\uFF0C\u6E05\u65E5\u5FD7 " + s(o.value.lastRun.deletedUpgradeLogCount) + " \u6761\uFF0C\u6E05\u901A\u77E5 " + s(o.value.lastRun.deletedNotificationRecordCount) + " \u6761 ", 1)
                  ])) : (r(), f("span", Ke, "\u5C1A\u672A\u6267\u884C\u8FC7\u8F6E\u8F6C\u6E05\u7406")),
                  n(_, {
                    size: "small",
                    type: "warning",
                    plain: "",
                    loading: B.value,
                    onClick: J
                  }, {
                    default: a(() => [
                      u(" \u7ACB\u5373\u6267\u884C\u6E05\u7406 ")
                    ]),
                    _: 1
                  }, 8, [
                    "loading"
                  ])
                ])
              ])
            ]),
            _: 1
          })) : D("", true),
          n(S, {
            shadow: "never"
          }, {
            header: a(() => [
              qe
            ]),
            default: a(() => {
              var _a;
              return [
                fe((r(), y(ee, {
                  data: ((_a = d.value) == null ? void 0 : _a.services) || [],
                  "row-key": "serviceId",
                  size: "small",
                  "empty-text": "\u6682\u65E0\u6258\u7BA1\u670D\u52A1\uFF0C\u8BF7\u5148\u5728\u670D\u52A1\u7BA1\u7406\u4E2D\u6DFB\u52A0\u670D\u52A1"
                }, {
                  default: a(() => [
                    n(v, {
                      label: "\u670D\u52A1\u540D / \u5C55\u793A\u540D",
                      "min-width": "180"
                    }, {
                      default: a(({ row: e }) => [
                        l("div", Ge, s(e.serviceName), 1),
                        l("div", Je, s(e.displayName), 1)
                      ]),
                      _: 1
                    }),
                    n(v, {
                      label: "\u5DE1\u68C0",
                      width: "80",
                      align: "center"
                    }, {
                      default: a(({ row: e }) => [
                        n(c, {
                          size: "small",
                          type: e.monitorEnabled ? "success" : "info",
                          effect: "plain"
                        }, {
                          default: a(() => [
                            u(s(e.monitorEnabled ? "\u5F00\u542F" : "\u5173\u95ED"), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type"
                        ])
                      ]),
                      _: 1
                    }),
                    n(v, {
                      label: "\u5F53\u524D\u72B6\u6001",
                      width: "110",
                      align: "center"
                    }, {
                      default: a(({ row: e }) => {
                        var _a2, _b;
                        return [
                          e.lastError ? (r(), y(F, {
                            key: 0,
                            content: e.lastError,
                            placement: "top"
                          }, {
                            default: a(() => {
                              var _a3, _b2;
                              return [
                                n(c, {
                                  size: "small",
                                  type: (_b2 = (_a3 = R[e.status]) == null ? void 0 : _a3.type) != null ? _b2 : "info"
                                }, {
                                  default: a(() => {
                                    var _a4, _b3;
                                    return [
                                      u(s((_b3 = (_a4 = R[e.status]) == null ? void 0 : _a4.label) != null ? _b3 : e.status), 1)
                                    ];
                                  }),
                                  _: 2
                                }, 1032, [
                                  "type"
                                ])
                              ];
                            }),
                            _: 2
                          }, 1032, [
                            "content"
                          ])) : (r(), y(c, {
                            key: 1,
                            size: "small",
                            type: (_b = (_a2 = R[e.status]) == null ? void 0 : _a2.type) != null ? _b : "info"
                          }, {
                            default: a(() => {
                              var _a3, _b2;
                              return [
                                u(s((_b2 = (_a3 = R[e.status]) == null ? void 0 : _a3.label) != null ? _b2 : e.status), 1)
                              ];
                            }),
                            _: 2
                          }, 1032, [
                            "type"
                          ]))
                        ];
                      }),
                      _: 1
                    }),
                    n(v, {
                      label: "\u5E94\u7528\u63A2\u6D3B",
                      "min-width": "195"
                    }, {
                      default: a(({ row: e }) => [
                        l("div", Qe, [
                          e.healthCheckType && e.healthCheckType !== "None" ? (r(), f(O, {
                            key: 0
                          }, [
                            n(F, {
                              content: [
                                e.appHealthMessage || "\u5C1A\u672A\u6267\u884C\u5E94\u7528\u7EA7\u63A2\u6D3B",
                                e.appHealthCheckedAt ? `\u63A2\u6D3B\u65F6\u95F4\uFF1A${e.appHealthCheckedAt}` : ""
                              ].filter(Boolean).join(" \xB7 "),
                              placement: "top"
                            }, {
                              default: a(() => {
                                var _a2, _b;
                                return [
                                  n(c, {
                                    size: "small",
                                    type: (_b = (_a2 = V[e.appHealthStatus]) == null ? void 0 : _a2.type) != null ? _b : "info"
                                  }, {
                                    default: a(() => {
                                      var _a3, _b2;
                                      return [
                                        u(s(e.healthCheckType) + " \xB7 " + s((_b2 = (_a3 = V[e.appHealthStatus]) == null ? void 0 : _a3.label) != null ? _b2 : e.appHealthStatus), 1)
                                      ];
                                    }),
                                    _: 2
                                  }, 1032, [
                                    "type"
                                  ])
                                ];
                              }),
                              _: 2
                            }, 1032, [
                              "content"
                            ]),
                            e.appHealthLatencyMs != null ? (r(), f("span", We, s(e.appHealthLatencyMs) + "ms ", 1)) : D("", true),
                            n(_, {
                              link: "",
                              type: "primary",
                              size: "small",
                              loading: z.value[e.serviceId],
                              onClick: (T) => Q(e)
                            }, {
                              default: a(() => [
                                u(" \u7ACB\u5373\u63A2\u6D3B ")
                              ]),
                              _: 2
                            }, 1032, [
                              "loading",
                              "onClick"
                            ])
                          ], 64)) : (r(), y(c, {
                            key: 1,
                            size: "small",
                            type: "info",
                            effect: "plain"
                          }, {
                            default: a(() => [
                              u(" \u672A\u914D\u7F6E ")
                            ]),
                            _: 1
                          }))
                        ])
                      ]),
                      _: 1
                    }),
                    n(v, {
                      label: "PID",
                      width: "90",
                      align: "center"
                    }, {
                      default: a(({ row: e }) => [
                        e.pid ? (r(), f("span", Xe, s(e.pid), 1)) : (r(), f("span", Ye, "-"))
                      ]),
                      _: 1
                    }),
                    n(v, {
                      label: "\u8FDB\u7A0B\u5B58\u6D3B",
                      width: "95",
                      align: "center"
                    }, {
                      default: a(({ row: e }) => [
                        e.pid ? (r(), y(c, {
                          key: 0,
                          size: "small",
                          type: e.isProcessAlive ? "success" : "danger",
                          effect: "light"
                        }, {
                          default: a(() => [
                            u(s(e.isProcessAlive ? "\u5B58\u6D3B" : "\u5DF2\u9000\u51FA"), 1)
                          ]),
                          _: 2
                        }, 1032, [
                          "type"
                        ])) : (r(), f("span", Ze, "-"))
                      ]),
                      _: 1
                    }),
                    n(v, {
                      label: "\u5185\u5B58 (MB)",
                      width: "105",
                      align: "right"
                    }, {
                      default: a(({ row: e }) => [
                        e.workingSetMb != null ? (r(), f("span", et, s(Number(e.workingSetMb).toFixed(1)) + " MB ", 1)) : (r(), f("span", tt, "-"))
                      ]),
                      _: 1
                    }),
                    n(v, {
                      label: "\u6700\u540E\u5DE1\u68C0\u65F6\u95F4",
                      width: "165"
                    }, {
                      default: a(({ row: e }) => [
                        l("span", at, s(e.lastCheckTime || "\u5C1A\u672A\u5DE1\u68C0"), 1)
                      ]),
                      _: 1
                    }),
                    n(v, {
                      label: "\u6700\u540E\u72B6\u6001\u53D8\u66F4",
                      width: "165"
                    }, {
                      default: a(({ row: e }) => [
                        l("span", st, s(e.lastStatusChangedTime || "-"), 1)
                      ]),
                      _: 1
                    }),
                    n(v, {
                      label: "\u5FEB\u6377\u64CD\u4F5C",
                      fixed: "right",
                      width: "215"
                    }, {
                      default: a(({ row: e }) => {
                        var _a2;
                        return [
                          l("div", lt, [
                            n(_, {
                              link: "",
                              type: "primary",
                              size: "small",
                              onClick: (T) => X(e)
                            }, {
                              default: a(() => [
                                u(" \u67E5\u770B\u65E5\u5FD7 ")
                              ]),
                              _: 2
                            }, 1032, [
                              "onClick"
                            ]),
                            n(_, {
                              link: "",
                              type: "primary",
                              size: "small",
                              onClick: (T) => Y(e)
                            }, {
                              default: a(() => [
                                u(" \u914D\u7F6E\u7F16\u8F91 ")
                              ]),
                              _: 2
                            }, 1032, [
                              "onClick"
                            ]),
                            n(_, {
                              link: "",
                              type: "warning",
                              size: "small",
                              loading: $.value[e.serviceId],
                              disabled: !((_a2 = d.value) == null ? void 0 : _a2.nssm.isAvailable),
                              onClick: (T) => Z(e)
                            }, {
                              default: a(() => [
                                u(" \u91CD\u542F ")
                              ]),
                              _: 2
                            }, 1032, [
                              "loading",
                              "disabled",
                              "onClick"
                            ])
                          ])
                        ];
                      }),
                      _: 1
                    })
                  ]),
                  _: 1
                }, 8, [
                  "data"
                ])), [
                  [
                    te,
                    b.value
                  ]
                ])
              ];
            }),
            _: 1
          }),
          n(ve, {
            visible: M.value,
            "onUpdate:visible": i[2] || (i[2] = (e) => M.value = e),
            service: P.value
          }, null, 8, [
            "visible",
            "service"
          ]),
          n(ye, {
            visible: I.value,
            "onUpdate:visible": i[3] || (i[3] = (e) => I.value = e),
            service: U.value,
            onRestarted: i[4] || (i[4] = (e) => m(true))
          }, null, 8, [
            "visible",
            "service"
          ])
        ]);
      };
    }
  });
}));
export {
  __tla,
  yt as default
};
