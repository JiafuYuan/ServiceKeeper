var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as L, u as W, q as w, v as P, A as q, w as H, c as m, h as y, i as e, V as N, b as s, r as p, j as Q, o as d, f as o, U as a, g as c, Q as D, R, e as u, P as j, a5 as J, __tla as __tla_0 } from "./index-BcuqSTbG.js";
import { u as g, __tla as __tla_1 } from "./hooks-CTm_qQ5H.js";
import { g as G, a as X, p as Y, __tla as __tla_2 } from "./monitor-B48S6hj3.js";
let ze;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e2) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let Z, ee, te, se, ne, le, oe, ae, ie, re, ce, ue, de, pe, _e, ve, me, fe, ge, be, ye, he, we, xe, ke, Ce;
  Z = {
    class: "p-1"
  };
  ee = {
    class: "flex flex-wrap items-center justify-between gap-2 pt-1"
  };
  te = {
    class: "flex items-center justify-between"
  };
  se = {
    class: "text-sm text-gray-500"
  };
  ne = {
    class: "text-3xl font-bold mt-2 mb-1"
  };
  le = {
    class: "text-xs text-gray-400"
  };
  oe = {
    class: "flex items-center justify-between"
  };
  ae = o("span", {
    class: "font-semibold"
  }, "\u8FD0\u884C\u5F15\u64CE\u4E0E\u72B6\u6001\u5206\u5E03", -1);
  ie = {
    class: "flex items-center gap-2"
  };
  re = {
    class: "ml-2 text-xs text-gray-500"
  };
  ce = {
    class: "ml-2 text-xs text-gray-500"
  };
  ue = {
    class: "font-mono text-xs break-all"
  };
  de = {
    class: "grid grid-cols-1 sm:grid-cols-2 gap-3"
  };
  pe = {
    class: "flex justify-between text-xs mb-1"
  };
  _e = {
    class: "text-gray-600"
  };
  ve = {
    class: "font-mono text-gray-500"
  };
  me = o("span", {
    class: "font-semibold"
  }, "\u5FEB\u6377\u5165\u53E3", -1);
  fe = {
    class: "grid grid-cols-2 gap-3"
  };
  ge = o("div", {
    class: "mt-4 p-3 rounded bg-gray-50 dark:bg-gray-800 text-xs text-gray-500 leading-6"
  }, " ServiceKeeper \u57FA\u4E8E SQLite\uFF08WAL \u6A21\u5F0F\uFF09\u4E0E NSSM \u6784\u5EFA\uFF0C\u652F\u6301\u5728\u7EBF\u914D\u7F6E\u6587\u4EF6\u5B89\u5168\u7F16\u8F91\uFF08JSON \u6821\u9A8C\u4E0E\u81EA\u52A8 .bak \u5907\u4EFD\uFF09\u3001\u53EA\u8BFB Windows SCM \u8FDB\u7A0B\u76D1\u63A7\u4E0E\u5B9E\u65F6\u65E5\u5FD7\u6D41\u62C9\u53D6\u3002 ", -1);
  be = {
    class: "flex items-center justify-between"
  };
  ye = o("span", {
    class: "font-semibold"
  }, "\u6258\u7BA1\u670D\u52A1\u5B9E\u65F6\u72B6\u6001\u4E00\u89C8", -1);
  he = {
    class: "flex items-center gap-3"
  };
  we = {
    key: 0,
    class: "font-mono"
  };
  xe = {
    key: 1,
    class: "text-gray-400"
  };
  ke = {
    key: 0,
    class: "font-mono"
  };
  Ce = {
    key: 1,
    class: "text-gray-400"
  };
  ze = L({
    name: "Welcome",
    __name: "index",
    setup(Se) {
      const v = W(), x = w(false), k = w(false), n = w(null), C = w(null), $ = {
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
      }, E = P(() => {
        var _a, _b, _c, _d, _e2, _f, _g;
        const l = n.value, i = (_a = l == null ? void 0 : l.totalCount) != null ? _a : 0, r = (_b = l == null ? void 0 : l.runningCount) != null ? _b : 0, b = ((_c = l == null ? void 0 : l.stoppedCount) != null ? _c : 0) + ((_d = l == null ? void 0 : l.notInstalledCount) != null ? _d : 0), _ = (_e2 = l == null ? void 0 : l.errorCount) != null ? _e2 : 0;
        return [
          {
            title: "\u6258\u7BA1\u670D\u52A1\u603B\u6570",
            value: i,
            sub: "\u5DF2\u5728 ServiceKeeper \u7EB3\u7BA1",
            icon: "ri:server-line",
            color: "#409EFF",
            bg: "#ecf5ff",
            to: "/keeper/services"
          },
          {
            title: "\u8FD0\u884C\u4E2D\u670D\u52A1",
            value: r,
            sub: "\u5B9E\u65F6\u76D1\u63A7\u72B6\u6001\u4E3A Running",
            icon: "ri:checkbox-circle-line",
            color: "#67C23A",
            bg: "#f0f9eb",
            to: "/keeper/monitor"
          },
          {
            title: "\u5DF2\u505C\u6B62 / \u672A\u5B89\u88C5",
            value: b,
            sub: `\u5DF2\u505C\u6B62 ${(_f = l == null ? void 0 : l.stoppedCount) != null ? _f : 0} \xB7 \u672A\u5B89\u88C5 ${(_g = l == null ? void 0 : l.notInstalledCount) != null ? _g : 0}`,
            icon: "ri:pause-circle-line",
            color: "#E6A23C",
            bg: "#fdf6ec",
            to: "/keeper/services"
          },
          {
            title: "\u5F02\u5E38\u72B6\u6001\u670D\u52A1",
            value: _,
            sub: _ === 0 ? "\u5F53\u524D\u65E0\u5F02\u5E38\u670D\u52A1" : "\u8BF7\u524D\u5F80\u8FD0\u884C\u76D1\u63A7\u6392\u67E5\u65E5\u5FD7",
            icon: "ri:alert-line",
            color: _ > 0 ? "#F56C6C" : "#67C23A",
            bg: _ > 0 ? "#fef0f0" : "#f0f9eb",
            to: "/keeper/monitor"
          }
        ];
      }), I = P(() => {
        var _a, _b, _c, _d, _e2, _f, _g, _h;
        const l = n.value, i = (l == null ? void 0 : l.totalCount) || 0, r = (b) => i > 0 ? Math.round(b / i * 100) : 0;
        return [
          {
            label: "\u8FD0\u884C\u4E2D",
            count: (_a = l == null ? void 0 : l.runningCount) != null ? _a : 0,
            percent: r((_b = l == null ? void 0 : l.runningCount) != null ? _b : 0),
            status: "success"
          },
          {
            label: "\u5DF2\u505C\u6B62",
            count: (_c = l == null ? void 0 : l.stoppedCount) != null ? _c : 0,
            percent: r((_d = l == null ? void 0 : l.stoppedCount) != null ? _d : 0),
            status: "warning"
          },
          {
            label: "\u672A\u5B89\u88C5",
            count: (_e2 = l == null ? void 0 : l.notInstalledCount) != null ? _e2 : 0,
            percent: r((_f = l == null ? void 0 : l.notInstalledCount) != null ? _f : 0),
            status: void 0
          },
          {
            label: "\u5F02\u5E38",
            count: (_g = l == null ? void 0 : l.errorCount) != null ? _g : 0,
            percent: r((_h = l == null ? void 0 : l.errorCount) != null ? _h : 0),
            status: "exception"
          }
        ];
      });
      function A() {
        return __async(this, null, function* () {
          x.value = true;
          try {
            const l = yield G();
            n.value = l.data;
          } catch (e2) {
          } finally {
            x.value = false;
          }
        });
      }
      function B() {
        return __async(this, null, function* () {
          k.value = true;
          try {
            const l = yield Y();
            n.value = l.data;
          } catch (e2) {
          } finally {
            k.value = false;
          }
        });
      }
      function F() {
        return __async(this, null, function* () {
          try {
            const l = yield X();
            C.value = l.data;
          } catch (e2) {
          }
        });
      }
      function V() {
        v.push({
          path: "/account-settings",
          query: {
            tab: "accountManagement"
          }
        });
      }
      return q(() => {
        A(), F();
      }), (l, i) => {
        var _a;
        const r = p("el-button"), b = p("el-alert"), _ = p("el-card"), S = p("el-col"), z = p("el-row"), M = p("el-tag"), h = p("el-descriptions-item"), O = p("el-descriptions"), T = p("el-progress"), f = p("el-table-column"), U = p("el-table"), K = Q("loading");
        return H((d(), m("div", Z, [
          ((_a = C.value) == null ? void 0 : _a.isUsingDefaultAdminPassword) ? (d(), y(b, {
            key: 0,
            class: "mb-4",
            type: "warning",
            "show-icon": "",
            closable: false,
            title: "\u68C0\u6D4B\u5230\u7BA1\u7406\u5458\u8D26\u53F7\u4ECD\u5728\u4F7F\u7528\u9ED8\u8BA4\u521D\u59CB\u5BC6\u7801\uFF0C\u5B58\u5728\u5B89\u5168\u98CE\u9669\uFF0C\u8BF7\u7ACB\u5373\u4FEE\u6539\u5BC6\u7801"
          }, {
            default: e(() => [
              o("div", ee, [
                o("span", null, a(C.value.message || "\u68C0\u6D4B\u5230\u7BA1\u7406\u5458\u8D26\u53F7\u4ECD\u5728\u4F7F\u7528\u9ED8\u8BA4\u521D\u59CB\u5BC6\u7801\uFF0C\u5B58\u5728\u5B89\u5168\u98CE\u9669\uFF0C\u8BF7\u7ACB\u5373\u4FEE\u6539\u5BC6\u7801\u3002"), 1),
                s(r, {
                  type: "warning",
                  size: "small",
                  onClick: V
                }, {
                  default: e(() => [
                    c(" \u7ACB\u5373\u4FEE\u6539\u5BC6\u7801 ")
                  ]),
                  _: 1
                })
              ])
            ]),
            _: 1
          })) : N("", true),
          n.value ? (d(), y(b, {
            key: 1,
            class: "mb-4",
            type: n.value.nssm.isAvailable ? "success" : "warning",
            "show-icon": "",
            closable: false,
            title: n.value.nssm.isAvailable ? `ServiceKeeper \u5C31\u7EEA \xB7 NSSM ${n.value.nssm.version || "unknown"}\uFF08${n.value.nssm.source}\uFF09 \xB7 \u540E\u53F0\u76D1\u63A7\u5F15\u64CE${n.value.engine.isEngineRunning ? "\u8FD0\u884C\u4E2D" : "\u672A\u8FD0\u884C"}` : "\u672A\u68C0\u6D4B\u5230 NSSM \u53EF\u6267\u884C\u6587\u4EF6",
            description: n.value.nssm.isAvailable ? `NSSM \u8DEF\u5F84\uFF1A${n.value.nssm.resolvedPath} \uFF5C \u6700\u8FD1\u5FC3\u8DF3\uFF1A${n.value.engine.lastHeartbeatTime || "\u521D\u59CB\u5316\u4E2D"}\uFF08\u5468\u671F ${n.value.engine.intervalSeconds}s\uFF09` : n.value.nssm.message
          }, null, 8, [
            "type",
            "title",
            "description"
          ])) : N("", true),
          s(z, {
            gutter: 16,
            class: "mb-4"
          }, {
            default: e(() => [
              (d(true), m(D, null, R(E.value, (t) => (d(), y(S, {
                key: t.title,
                xs: 24,
                sm: 12,
                lg: 6,
                class: "mb-3 lg:mb-0"
              }, {
                default: e(() => [
                  s(_, {
                    shadow: "hover",
                    class: "cursor-pointer transition-all",
                    onClick: (Me) => u(v).push(t.to)
                  }, {
                    default: e(() => [
                      o("div", te, [
                        o("div", null, [
                          o("div", se, a(t.title), 1),
                          o("div", ne, a(t.value), 1),
                          o("div", le, a(t.sub), 1)
                        ]),
                        o("div", {
                          class: "w-14 h-14 rounded-lg flex items-center justify-center",
                          style: j({
                            backgroundColor: t.bg
                          })
                        }, [
                          (d(), y(J(u(g)(t.icon)), {
                            style: j({
                              color: t.color,
                              fontSize: "28px"
                            })
                          }, null, 8, [
                            "style"
                          ]))
                        ], 4)
                      ])
                    ]),
                    _: 2
                  }, 1032, [
                    "onClick"
                  ])
                ]),
                _: 2
              }, 1024))), 128))
            ]),
            _: 1
          }),
          s(z, {
            gutter: 16,
            class: "mb-4"
          }, {
            default: e(() => [
              s(S, {
                xs: 24,
                lg: 15,
                class: "mb-4 lg:mb-0"
              }, {
                default: e(() => [
                  s(_, {
                    shadow: "never",
                    class: "h-full"
                  }, {
                    header: e(() => [
                      o("div", oe, [
                        ae,
                        o("div", ie, [
                          s(r, {
                            size: "small",
                            icon: u(g)("ri:pulse-line"),
                            loading: k.value,
                            onClick: B
                          }, {
                            default: e(() => [
                              c(" \u7ACB\u5373\u5DE1\u68C0 ")
                            ]),
                            _: 1
                          }, 8, [
                            "icon",
                            "loading"
                          ]),
                          s(r, {
                            size: "small",
                            icon: u(g)("ep:refresh"),
                            onClick: A
                          }, {
                            default: e(() => [
                              c(" \u5237\u65B0\u6982\u89C8 ")
                            ]),
                            _: 1
                          }, 8, [
                            "icon"
                          ])
                        ])
                      ])
                    ]),
                    default: e(() => [
                      n.value ? (d(), y(O, {
                        key: 0,
                        column: 2,
                        border: "",
                        size: "small",
                        class: "mb-4"
                      }, {
                        default: e(() => [
                          s(h, {
                            label: "NSSM \u72B6\u6001"
                          }, {
                            default: e(() => [
                              s(M, {
                                type: n.value.nssm.isAvailable ? "success" : "danger",
                                size: "small"
                              }, {
                                default: e(() => [
                                  c(a(n.value.nssm.isAvailable ? "\u53EF\u7528" : "\u672A\u5C31\u7EEA"), 1)
                                ]),
                                _: 1
                              }, 8, [
                                "type"
                              ]),
                              o("span", re, a(n.value.nssm.version || "-") + "\uFF08" + a(n.value.nssm.source) + "\uFF09 ", 1)
                            ]),
                            _: 1
                          }),
                          s(h, {
                            label: "\u76D1\u63A7\u5F15\u64CE"
                          }, {
                            default: e(() => [
                              s(M, {
                                type: n.value.engine.isEngineRunning ? "success" : "danger",
                                size: "small"
                              }, {
                                default: e(() => [
                                  c(a(n.value.engine.isEngineRunning ? "\u8FD0\u884C\u4E2D" : "\u5DF2\u505C\u6B62"), 1)
                                ]),
                                _: 1
                              }, 8, [
                                "type"
                              ]),
                              o("span", ce, " \u5468\u671F " + a(n.value.engine.intervalSeconds) + "s \xB7 \u5DF2\u5DE1\u68C0 " + a(n.value.engine.totalPollCycles) + " \u8F6E ", 1)
                            ]),
                            _: 1
                          }),
                          s(h, {
                            label: "\u6700\u8FD1\u5FC3\u8DF3\u65F6\u95F4"
                          }, {
                            default: e(() => [
                              c(a(n.value.engine.lastHeartbeatTime || "\u7B49\u5F85\u9996\u8F6E\u5FC3\u8DF3"), 1)
                            ]),
                            _: 1
                          }),
                          s(h, {
                            label: "NSSM \u8DEF\u5F84"
                          }, {
                            default: e(() => [
                              o("span", ue, a(n.value.nssm.resolvedPath || "\u672A\u627E\u5230"), 1)
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      })) : N("", true),
                      o("div", de, [
                        (d(true), m(D, null, R(I.value, (t) => (d(), m("div", {
                          key: t.label
                        }, [
                          o("div", pe, [
                            o("span", _e, a(t.label), 1),
                            o("span", ve, a(t.count) + " (" + a(t.percent) + "%) ", 1)
                          ]),
                          s(T, {
                            percentage: t.percent,
                            status: t.status,
                            "stroke-width": 8,
                            "show-text": false
                          }, null, 8, [
                            "percentage",
                            "status"
                          ])
                        ]))), 128))
                      ])
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              }),
              s(S, {
                xs: 24,
                lg: 9
              }, {
                default: e(() => [
                  s(_, {
                    shadow: "never",
                    class: "h-full"
                  }, {
                    header: e(() => [
                      me
                    ]),
                    default: e(() => [
                      o("div", fe, [
                        s(r, {
                          type: "primary",
                          icon: u(g)("ri:apps-2-line"),
                          onClick: i[0] || (i[0] = (t) => u(v).push("/keeper/services"))
                        }, {
                          default: e(() => [
                            c(" \u670D\u52A1\u7BA1\u7406 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ]),
                        s(r, {
                          type: "success",
                          plain: "",
                          icon: u(g)("ri:pulse-line"),
                          onClick: i[1] || (i[1] = (t) => u(v).push("/keeper/monitor"))
                        }, {
                          default: e(() => [
                            c(" \u8FD0\u884C\u76D1\u63A7 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ]),
                        s(r, {
                          plain: "",
                          icon: u(g)("ri:admin-line"),
                          onClick: i[2] || (i[2] = (t) => u(v).push("/system/user/index"))
                        }, {
                          default: e(() => [
                            c(" \u7528\u6237\u6743\u9650\u7BA1\u7406 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ]),
                        s(r, {
                          plain: "",
                          icon: u(g)("ri:history-fill"),
                          onClick: i[3] || (i[3] = (t) => u(v).push("/system/audit/index"))
                        }, {
                          default: e(() => [
                            c(" \u7CFB\u7EDF\u64CD\u4F5C\u65E5\u5FD7 ")
                          ]),
                          _: 1
                        }, 8, [
                          "icon"
                        ])
                      ]),
                      ge
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              })
            ]),
            _: 1
          }),
          s(_, {
            shadow: "never"
          }, {
            header: e(() => [
              o("div", be, [
                ye,
                o("div", he, [
                  s(r, {
                    link: "",
                    type: "primary",
                    onClick: i[4] || (i[4] = (t) => u(v).push("/keeper/monitor"))
                  }, {
                    default: e(() => [
                      c(" \u8FDB\u5165\u8FD0\u884C\u76D1\u63A7 ")
                    ]),
                    _: 1
                  }),
                  s(r, {
                    link: "",
                    type: "primary",
                    onClick: i[5] || (i[5] = (t) => u(v).push("/keeper/services"))
                  }, {
                    default: e(() => [
                      c(" \u7BA1\u7406\u5168\u90E8\u670D\u52A1 ")
                    ]),
                    _: 1
                  })
                ])
              ])
            ]),
            default: e(() => {
              var _a2;
              return [
                s(U, {
                  data: (((_a2 = n.value) == null ? void 0 : _a2.services) || []).slice(0, 10),
                  size: "small",
                  "empty-text": "\u6682\u65E0\u6258\u7BA1\u670D\u52A1\uFF0C\u70B9\u51FB\u201C\u670D\u52A1\u7BA1\u7406\u201D\u65B0\u589E\u7B2C\u4E00\u4E2A\u6258\u7BA1\u670D\u52A1"
                }, {
                  default: e(() => [
                    s(f, {
                      prop: "serviceName",
                      label: "\u670D\u52A1\u540D",
                      "min-width": "140",
                      "show-overflow-tooltip": ""
                    }),
                    s(f, {
                      prop: "displayName",
                      label: "\u5C55\u793A\u540D",
                      "min-width": "150",
                      "show-overflow-tooltip": ""
                    }),
                    s(f, {
                      label: "\u72B6\u6001",
                      width: "100",
                      align: "center"
                    }, {
                      default: e(({ row: t }) => {
                        var _a3, _b;
                        return [
                          s(M, {
                            size: "small",
                            type: (_b = (_a3 = $[t.status]) == null ? void 0 : _a3.type) != null ? _b : "info"
                          }, {
                            default: e(() => {
                              var _a4, _b2;
                              return [
                                c(a((_b2 = (_a4 = $[t.status]) == null ? void 0 : _a4.label) != null ? _b2 : t.status), 1)
                              ];
                            }),
                            _: 2
                          }, 1032, [
                            "type"
                          ])
                        ];
                      }),
                      _: 1
                    }),
                    s(f, {
                      label: "PID",
                      width: "85",
                      align: "center"
                    }, {
                      default: e(({ row: t }) => [
                        t.pid ? (d(), m("span", we, a(t.pid), 1)) : (d(), m("span", xe, "-"))
                      ]),
                      _: 1
                    }),
                    s(f, {
                      label: "\u5185\u5B58 (MB)",
                      width: "100",
                      align: "right"
                    }, {
                      default: e(({ row: t }) => [
                        t.workingSetMb != null ? (d(), m("span", ke, a(Number(t.workingSetMb).toFixed(1)) + " MB ", 1)) : (d(), m("span", Ce, "-"))
                      ]),
                      _: 1
                    }),
                    s(f, {
                      prop: "workDirectory",
                      label: "\u5DE5\u4F5C\u76EE\u5F55",
                      "min-width": "200",
                      "show-overflow-tooltip": ""
                    }),
                    s(f, {
                      label: "\u6700\u540E\u5DE1\u68C0\u65F6\u95F4",
                      width: "165"
                    }, {
                      default: e(({ row: t }) => [
                        c(a(t.lastCheckTime || "\u5C1A\u672A\u5DE1\u68C0"), 1)
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }, 8, [
                  "data"
                ])
              ];
            }),
            _: 1
          })
        ])), [
          [
            K,
            x.value
          ]
        ]);
      };
    }
  });
}));
export {
  __tla,
  ze as default
};
